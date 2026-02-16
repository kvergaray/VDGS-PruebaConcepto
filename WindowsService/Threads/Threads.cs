using System;
using System.Collections;
using System.Configuration;
using log4net;
using System.Reflection;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text;
using System.Xml.Linq;
using System.Collections.Generic;
using System.IO;

namespace WindowsService.Threads
{
    public class Threads
    {
        public static readonly ILog logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        static string apiKeepalive = ConfigurationManager.AppSettings["api.Keepalive"];
        static string apiNombre1 = ConfigurationManager.AppSettings["api.nombre1"];
        static string apiNombre2 = ConfigurationManager.AppSettings["api.nombre2"];
        static string rutaArchivo = ConfigurationManager.AppSettings["xmlPath"]+ ConfigurationManager.AppSettings["fileName"];

        public async System.Threading.Tasks.Task InicioAsync()
        {
            
            
            // Simulación de datos para puertas de embarque
            List<PuertaDeEmbarque> puertas = new List<PuertaDeEmbarque>
            {
                new PuertaDeEmbarque { Id = "A1", KeepAlive = new KeepAliveData() },
                new PuertaDeEmbarque { Id = "A2", KeepAlive = new KeepAliveData() }
            };

            // Crear archivos XML iniciales
            foreach (var puerta in puertas)
            {
                CreateInitialXml(puerta);
            }

            // Simular una respuesta de la API y actualizar los XML
            foreach (var puerta in puertas)
            {
                Console.WriteLine("Solicitud GET: /Keepalive");
                string response = await GetKeepaliveRequest(apiKeepalive);

                Console.WriteLine("Respuesta recibida:");
                Console.WriteLine(response);
                
                UpdateXml(response, puerta.Id);
            }
        }

        private void CreateInitialXml(PuertaDeEmbarque puerta)
        {
            XDocument initialXml = new XDocument(
                new XElement("SGI_Data",
                    new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                    new XElement("Puerta",
                        new XAttribute("id", puerta.Id),
                        new XElement("KeepAlive",
                            new XAttribute("version", ""),
                            new XAttribute("msgId", ""),
                            new XElement("tiempo_de_espera",
                                new XAttribute(XNamespace.Get("http://www.w3.org/2001/XMLSchema-instance") + "nil", "true"))
                        )
                    )
                )
            );

            string fileName = $"Puerta_{puerta.Id}.xml";
            initialXml.Save(fileName);
            Console.WriteLine($"Archivo inicial creado: {fileName}");
        }

        static async Task<string> GetKeepaliveRequest(string url)
        {
            /*
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode(); 
                    string responseBody = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Respuesta: {responseBody}");
                    return responseBody;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en la solicitud GET: {ex.Message}");
                    return string.Empty;
                }
            }
            */

            // Simulación de la respuesta de la API
            await Task.Delay(100); // Simular un retraso para imitar una solicitud real
            return @"
                    <SGI_Data xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance'>
                        <KeepAlive version='1.0' msgId='82'>
                            <tiempo_de_espera>20</tiempo_de_espera>
                        </KeepAlive>
                    </SGI_Data>";
        }


        private void UpdateXml(string xmlInput, string puertaId)
        {
            try
            {
                string fileName = $"Puerta_{puertaId}.xml";

                if (File.Exists(fileName))
                {
                    // Cargar el XML existente
                    XDocument existingXml = XDocument.Load(fileName);

                    // Procesar el XML de respuesta
                    XDocument inputXml = XDocument.Parse(xmlInput);
                    XElement keepAliveElement = inputXml.Root.Element("KeepAlive");

                    if (keepAliveElement != null)
                    {
                        // Extraer valores de la respuesta
                        string version = keepAliveElement.Attribute("version")?.Value;
                        string msgId = keepAliveElement.Attribute("msgId")?.Value;
                        string tiempoDeEspera = keepAliveElement.Element("tiempo_de_espera")?.Value;

                        // Actualizar el XML existente
                        XElement existingKeepAlive = existingXml.Root.Element("Puerta")?.Element("KeepAlive");
                        if (existingKeepAlive != null)
                        {
                            existingKeepAlive.SetAttributeValue("version", version ?? "");
                            existingKeepAlive.SetAttributeValue("msgId", msgId ?? "");
                            XElement existingTiempoDeEspera = existingKeepAlive.Element("tiempo_de_espera");
                            if (existingTiempoDeEspera != null)
                            {
                                existingTiempoDeEspera.Value = tiempoDeEspera ?? "";
                                existingTiempoDeEspera.RemoveAttributes(); // Eliminar atributo nil si tiene valor
                            }
                        }

                        // Guardar el XML actualizado
                        existingXml.Save(fileName);
                        Console.WriteLine($"Archivo actualizado: {fileName}");
                    }
                    else
                    {
                        Console.WriteLine($"No se encontró el elemento 'KeepAlive' en la respuesta de la puerta {puertaId}.");
                    }
                }
                else
                {
                    Console.WriteLine($"El archivo {fileName} no existe.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar el XML para la puerta {puertaId}: {ex.Message}");
            }
        }
    }
}