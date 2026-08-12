using CasosDeUso.DTOs.DTOsObservacion;
using CasosDeUso.InterfacesServicios;
using ExcepcionesPropias;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace API.Servicios
{
    public class ServicioGeminiObservacion : IServicioGeminiObservacion
    {
        private string _apiKey;
        private string _url;

        public ServicioGeminiObservacion(IConfiguration configuration)
        {
            // Se obtiene la API key configurada en appsettings.
            _apiKey = configuration.GetValue<string>("Gemini:ApiKey");

            // Se obtiene la URL del endpoint generateContent de Gemini.
            _url = configuration.GetValue<string>("Gemini:Url");
        }

        public DTOResultadoGeminiObservacion EvaluarAstrofotografia(DTOConsultaGeminiAstrofotografia dto)
        {
            // Se valida que el DTO no sea nulo.
            if (dto == null)
            {
                throw new DatosInvalidosException("Debe ingresar los datos para evaluar la astrofotografía");
            }

            // Se consume Gemini enviando los datos de astrofotografía.
            return ConsumirGemini(dto, "astrofotografía");
        }

        public DTOResultadoGeminiObservacion EvaluarVisual(DTOConsultaGeminiVisual dto)
        {
            // Se valida que el DTO no sea nulo.
            if (dto == null)
            {
                throw new DatosInvalidosException("Debe ingresar los datos para evaluar la observación visual");
            }

            // Se consume Gemini enviando los datos de observación visual.
            return ConsumirGemini(dto, "observación visual directa");
        }

        private DTOResultadoGeminiObservacion ConsumirGemini(object datosEvaluacion, string tipoObservacion)
        {
            // Se valida que exista API key.
            if (string.IsNullOrWhiteSpace(_apiKey))
            {
                throw new ConflictException("No se configuró la API key de Gemini");
            }

            // Se valida que exista URL.
            if (string.IsNullOrWhiteSpace(_url))
            {
                throw new ConflictException("No se configuró la URL de Gemini");
            }

            // Se convierte a JSON el objeto técnico que se enviará a Gemini.
            string jsonDatos = JsonSerializer.Serialize(datosEvaluacion, new JsonSerializerOptions()
            {
                WriteIndented = true
            });

            // Se arma el prompt con instrucciones claras para Gemini.
            string prompt =
            "Evaluá si el equipo indicado es adecuado para realizar " + tipoObservacion + " del objeto celeste indicado. " +
            "Respondé solamente con un objeto JSON válido. " +
            "No agregues introducciones, markdown, explicaciones ni texto fuera del JSON. " +
            "El JSON debe tener exactamente estas propiedades: indicador y detalle. " +
            "El indicador debe ser IDEAL, ADECUADO o NO RECOMENDABLE. " +
            "Si el indicador es IDEAL, detalle debe ser una cadena vacía. " +
            "Si el indicador es ADECUADO o NO RECOMENDABLE, detalle debe explicar brevemente el motivo en español, con máximo 300 caracteres. " +
            "Datos a evaluar: " + jsonDatos;

            // Se arma el esquema de respuesta esperado.
            Dictionary<string, object> responseSchema = new Dictionary<string, object>()
            {
                ["type"] = "OBJECT",
                ["properties"] = new Dictionary<string, object>()
                {
                    ["indicador"] = new Dictionary<string, object>()
                    {
                        ["type"] = "STRING",
                        ["enum"] = new string[] { "IDEAL", "ADECUADO", "NO RECOMENDABLE" }
                    },
                    ["detalle"] = new Dictionary<string, object>()
                    {
                        ["type"] = "STRING"
                    }
                },
                ["required"] = new string[] { "indicador", "detalle" },
                ["propertyOrdering"] = new string[] { "indicador", "detalle" }
            };

            // Se arma el body que espera generateContent usando respuesta estructurada JSON.
            object body = new
            {
                contents = new object[]
    {
        new
        {
            parts = new object[]
            {
                new
                {
                    text = prompt
                }
            }
        }
    },
                generationConfig = new
                {
                    temperature = 0,
                    maxOutputTokens = 1024,
                    thinkingConfig = new
                    {
                        thinkingBudget = 0
                    },
                    responseMimeType = "application/json",
                    responseSchema = responseSchema
                }
            };

            // Se serializa el body completo.
            string bodyJson = JsonSerializer.Serialize(body);

            HttpClient client = new HttpClient();

            // Se agrega la API key en el header de la request.
            client.DefaultRequestHeaders.Add("x-goog-api-key", _apiKey);

            StringContent contenido = new StringContent(bodyJson, Encoding.UTF8, "application/json");

            // Se llama a Gemini.
            Task<HttpResponseMessage> tarea = client.PostAsync(_url, contenido);
            tarea.Wait();

            HttpResponseMessage respuesta = tarea.Result;

            // Se lee el contenido de la respuesta.
            Task<string> datosRespuesta = respuesta.Content.ReadAsStringAsync();
            datosRespuesta.Wait();

            string resultado = datosRespuesta.Result;

            if (!respuesta.IsSuccessStatusCode)
            {
                if (string.IsNullOrWhiteSpace(resultado))
                {
                    resultado = "Error al consumir el servicio de Gemini";
                }

                throw new Exception(resultado);
            }

            // Se extrae el JSON generado por Gemini.
            string textoGemini = ExtraerTextoGemini(resultado);

            // Se limpia por seguridad, por si Gemini devuelve bloques markdown.
            // Se limpia por seguridad, por si Gemini devuelve bloques markdown o texto extra.
            textoGemini = LimpiarJsonGemini(textoGemini);

            // Se intenta extraer el JSON si Gemini devolvió texto adicional.
            textoGemini = ExtraerJsonDesdeTexto(textoGemini);

            DTOResultadoGeminiObservacion dtoResultado;

            try
            {
                dtoResultado = JsonSerializer.Deserialize<DTOResultadoGeminiObservacion>(
                    textoGemini,
                    new JsonSerializerOptions()
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );
            }
            catch (Exception)
            {
                throw new DatosInvalidosException("Gemini no devolvió un JSON válido. Respuesta recibida: " + textoGemini);
            }

            if (dtoResultado == null)
            {
                throw new ConflictException("No se pudo interpretar la respuesta de Gemini");
            }

            // Se valida y normaliza la respuesta.
            ValidarResultado(dtoResultado);

            return dtoResultado;
        }

        private string ExtraerTextoGemini(string respuestaGemini)
        {
            try
            {
                using JsonDocument documento = JsonDocument.Parse(respuestaGemini);

                JsonElement root = documento.RootElement;

                JsonElement candidato = root
                    .GetProperty("candidates")[0];

                string finishReason = "";

                if (candidato.TryGetProperty("finishReason", out JsonElement finishReasonElement))
                {
                    finishReason = finishReasonElement.GetString();
                }

                JsonElement parts = candidato
                    .GetProperty("content")
                    .GetProperty("parts");

                StringBuilder textoCompleto = new StringBuilder();

                foreach (JsonElement part in parts.EnumerateArray())
                {
                    if (part.TryGetProperty("text", out JsonElement textElement))
                    {
                        string textoParte = textElement.GetString();

                        if (!string.IsNullOrEmpty(textoParte))
                        {
                            textoCompleto.Append(textoParte);
                        }
                    }
                }

                string texto = textoCompleto.ToString();

                if (string.IsNullOrWhiteSpace(texto))
                {
                    throw new ConflictException("Gemini no devolvió contenido. FinishReason: " + finishReason);
                }

                if (!string.IsNullOrWhiteSpace(finishReason) && finishReason != "STOP")
                {
                    throw new ConflictException("Gemini no finalizó correctamente. FinishReason: " + finishReason + ". Respuesta parcial: " + texto);
                }

                return texto;
            }
            catch (Exception ex)
            {
                throw new DatosInvalidosException("No se pudo leer la respuesta de Gemini. " + ex.Message);
            }
        }

        private string LimpiarJsonGemini(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return "";
            }

            texto = texto.Trim();

            // Se limpian posibles bloques markdown.
            texto = texto.Replace("```json", "");
            texto = texto.Replace("```", "");

            return texto.Trim();
        }

        private void ValidarResultado(DTOResultadoGeminiObservacion resultado)
        {
            if (string.IsNullOrWhiteSpace(resultado.Indicador))
            {
                throw new ConflictException("Gemini no devolvió indicador");
            }

            string indicador = resultado.Indicador.Trim().ToUpper();

            if (indicador != "IDEAL" &&
                indicador != "ADECUADO" &&
                indicador != "NO RECOMENDABLE" &&
                indicador != "NO_RECOMENDABLE")
            {
                throw new ConflictException("Gemini devolvió un indicador no válido");
            }

            // Se normaliza para que después el mapper pueda convertirlo al enum.
            if (indicador == "NO_RECOMENDABLE")
            {
                indicador = "NO RECOMENDABLE";
            }

            resultado.Indicador = indicador;

            if (resultado.Detalle == null)
            {
                resultado.Detalle = "";
            }

            if (resultado.Detalle.Length > 300)
            {
                resultado.Detalle = resultado.Detalle.Substring(0, 300);
            }
        }

        private string ExtraerJsonDesdeTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                throw new DatosInvalidosException("Gemini devolvió una respuesta vacía");
            }

            texto = texto.Trim();

            // Si ya empieza y termina como JSON, se devuelve tal cual.
            if (texto.StartsWith("{") && texto.EndsWith("}"))
            {
                return texto;
            }

            // Si Gemini agregó texto antes o después, se intenta tomar el bloque JSON.
            int inicio = texto.IndexOf('{');
            int fin = texto.LastIndexOf('}');

            if (inicio >= 0 && fin > inicio)
            {
                return texto.Substring(inicio, fin - inicio + 1);
            }

            throw new DatosInvalidosException("Gemini no devolvió JSON. Respuesta recibida: " + texto);
        }
    }
}