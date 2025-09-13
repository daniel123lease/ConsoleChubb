using CotizaSeguro_consola.Common;
using CotizaSeguro_consola.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;
using System.Xml.XPath;

namespace CotizaSeguro_consola.Providers
{
    class InsuranceQuoter_MarshLorant_Provider
    {

        public bool InsuranceQuoter(int idCotizacion)
        {
            bool result = false;
            string sql = "";
           
            int idPago = 0;
            int idPrograma = 0;

            sql =       " SELECT ID_PAGO";
            sql = sql + "      , ID_PROGRAMA";
            sql = sql + " FROM dbo.BD_COTIZACION";
            sql = sql + " WHERE  ID_COTIZACION = 0" + idCotizacion;
            DataSet dsCondiciones = DbContext.executeQueryDatasSet(sql);

            if (dsCondiciones.Tables[0].Rows.Count > 0)
            {
                idPago      = Convert.ToInt32(dsCondiciones.Tables[0].Rows[0]["ID_PAGO"]);
                idPrograma  = Convert.ToInt32(dsCondiciones.Tables[0].Rows[0]["ID_PROGRAMA"]);                
            }

            sql = "EXEC SP_LORANT_Cotiza_ConsoleApp " + idCotizacion;
            DataSet dsPrimasMarshLorant = DbContext.executeQueryDatasSet(sql);

            if(idPago != 3)
            {
                if (dsPrimasMarshLorant.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow drPrimasMarshLorant in dsPrimasMarshLorant.Tables[0].Rows)
                    {
                        string idPrimaWS                = drPrimasMarshLorant["ID_PRIMA_WS"].ToString();
                        string idPaquete                = drPrimasMarshLorant["ID_PAQUETE"].ToString(); //0: Todos los paquetes
                        string idEstado                 = drPrimasMarshLorant["ID_ESTADO"].ToString();
                        string idNuevas                 = drPrimasMarshLorant["ID_NUEVAS"].ToString();
                        string idEmpleado               = "1";
                        string idOperacion              = "4";
                        string idPlazo                  = drPrimasMarshLorant["ID_PLAZO"].ToString(); //0: Todos los plazos
                        string idTipoUnidad             = drPrimasMarshLorant["ID_TIPO_UNIDAD"].ToString();
                        string idUso                    = drPrimasMarshLorant["ID_USO"].ToString();
                        string idDescripcion            = drPrimasMarshLorant["ID_DESCRIPCION"].ToString();
                        string modelo                   = drPrimasMarshLorant["MODELO"].ToString();
                        string numeroAgencia            = drPrimasMarshLorant["NUMERO_AGENCIA"].ToString();
                        string idAseguradora            = drPrimasMarshLorant["ID_ASEGURADORA"].ToString(); //0: Todas las aseguradoras
                        string idFormaPago              = drPrimasMarshLorant["ID_FORMA_PAGO"].ToString();
                        string sumaAsegurada            = drPrimasMarshLorant["SUMA_ASEGURADA"].ToString();
                        string sumaAccesorio            = drPrimasMarshLorant["SUMA_ACCESORIO"].ToString();
                        string sumaEquipoEspecial       = drPrimasMarshLorant["SUMA_EQUIPO_ESPECIAL"].ToString();
                        string idTipoIva                = drPrimasMarshLorant["ID_TIPO_IVA"].ToString();
                        string idCliente                = drPrimasMarshLorant["ID_CLIENTE"].ToString();
                        string codigoPostal             = drPrimasMarshLorant["CODIGO_POSTAL"].ToString();
                        string identificadorCliente     = drPrimasMarshLorant["IDENTIFICADOR_CLIENTE"].ToString();

                        string userLorant = "";
                        string passLorant = "";
                        string urlProd = "";

                        sql =       " SELECT Usuario";
                        sql = sql + "     , Password";
                        sql = sql + "     , UrlTest";
                        sql = sql + "     , UrlProd";
                        sql = sql + " FROM dbo.LORANT_Config";
                        sql = sql + " WHERE IdCliente = 0" + idCliente;
                        DataSet dsConfigMarshLorant = DbContext.executeQueryDatasSet(sql);
           
                        if (dsConfigMarshLorant.Tables[0].Rows.Count > 0)
                        {
                            userLorant  = dsConfigMarshLorant.Tables[0].Rows[0]["Usuario"].ToString();
                            passLorant  = dsConfigMarshLorant.Tables[0].Rows[0]["Password"].ToString();
                            urlProd     = dsConfigMarshLorant.Tables[0].Rows[0]["UrlProd"].ToString();
                        }

                        if (userLorant != "" && passLorant != "")
                        {
                            string txtRequest = "";
                            string txtResponse = "";

                            txtRequest = "<?xml version='1.0' encoding='utf-8'?>" +
                            "<soap:Envelope xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:xsd='http://www.w3.org/2001/XMLSchema' xmlns:soap='http://schemas.xmlsoap.org/soap/envelope/'>" +
                                "<soap:Body>" +
                                    "<Cotiza_XML xmlns='http://tempuri.org/lmscover_serv1/Service1'>" +
                                        "<cotizar>" +
                                            "<![CDATA[<COTIZACION>" +
                                                "<USUARIO>" + userLorant + "</USUARIO>" +
                                                "<PASSWORD>" + passLorant + "</PASSWORD>" +
                                                "<ID_PAQUETE>" + idPaquete + "</ID_PAQUETE>" +
                                                "<ID_ESTADO>" + idEstado + "</ID_ESTADO>" +
                                                "<ID_NUEVAS>" + idNuevas + "</ID_NUEVAS>" +
                                                "<ID_EMPLEADO>" + idEmpleado + "</ID_EMPLEADO>" +
                                                "<ID_OPERACION>" + idOperacion + "</ID_OPERACION>" +
                                                "<ID_PLAZO>" + idPlazo + "</ID_PLAZO>" +
                                                "<ID_TIPO_UNIDAD>" + idTipoUnidad + "</ID_TIPO_UNIDAD>" +
                                                "<ID_USO>" + idUso + "</ID_USO>" +
                                                "<ID_DESCRIPCION>" + idDescripcion + "</ID_DESCRIPCION>" +
                                                "<MODELO>" + modelo + "</MODELO>" +
                                                "<NUMERO_AGENCIA>" + numeroAgencia + "</NUMERO_AGENCIA>" +
                                                "<ID_ASEGURADORA>" + idAseguradora + "</ID_ASEGURADORA>" +
                                                "<ID_FORMA_PAGO>" + idFormaPago + "</ID_FORMA_PAGO>" +
                                                "<SUMA_ASEGURADA>" + sumaAsegurada + "</SUMA_ASEGURADA>" +
                                                "<SUMA_ACCESORIO>" + sumaAccesorio + "</SUMA_ACCESORIO>" +
                                                "<SUMA_EQUIPO_ESPECIAL>" + sumaEquipoEspecial + "</SUMA_EQUIPO_ESPECIAL>" +
                                                "<ID_TIPO_IVA>" + idTipoIva + "</ID_TIPO_IVA>" +
                                                "<ID_CLIENTE>" + idCliente + "</ID_CLIENTE>" +
                                                "<PRIMA_TOTAL>0</PRIMA_TOTAL>" +
                                                "<NUMERO_CREDITO>" + idCotizacion + "</NUMERO_CREDITO>" +
                                                "<SALDO_INSOLUTO>0</SALDO_INSOLUTO>" +
                                                "<ID_PLAZO_FINANCIADO>0</ID_PLAZO_FINANCIADO>" +
                                                "<CODIGO_POSTAL>" + codigoPostal + "</CODIGO_POSTAL>" +
                                                "<IDENTIFICADOR_CLIENTE>" + identificadorCliente + "</IDENTIFICADOR_CLIENTE>" +
                                              "</COTIZACION>]]>" +
                                        "</cotizar>" +
                                    "</Cotiza_XML>" +
                                "</soap:Body>" +
                            "</soap:Envelope>";

                            sql = "UPDATE BD_PRIMA_LORANT_WS SET REQUEST='" + txtRequest.Replace("'", "''") + "', FEC_REGISTRO = GETDATE() WHERE ID_COT = 0" + idCotizacion;
                            DbContext.executeQuery(sql);

                            txtResponse = HttpPostRequest(urlProd, txtRequest);

                            txtResponse = txtResponse.Replace("&lt;", "<").Replace("&gt;", ">");

                            sql = "UPDATE BD_PRIMA_LORANT_WS SET RESPONSE='" + txtResponse + "' WHERE ID_COT = 0" + idCotizacion;
                            DbContext.executeQuery(sql);

                            txtResponse = txtResponse.Replace("<![CDATA[", "").Replace("]]>", "");

                            XmlDocument doc = new XmlDocument();
                            doc.LoadXml(txtResponse);

                            XmlNamespaceManager xmlns = getAllNamespaces(doc);

                            XmlNode node = doc.SelectSingleNode("soap:Envelope", xmlns)
                                                      .SelectSingleNode("soap:Body", xmlns)
                                                      .SelectSingleNode("ns6:Cotiza_XMLResponse", xmlns)
                                                      .SelectSingleNode("ns6:Cotiza_XMLResult", xmlns)
                                                      .SelectSingleNode("ns7:Esquema_Cotizacion", xmlns);

                            string error = node.SelectSingleNode("ns7:ERROR", xmlns).SelectSingleNode("ns7:Error", xmlns).InnerText.ToString();

                            if (String.IsNullOrEmpty(error))
                            {
                                if (node.HasChildNodes)
                                {
                                    foreach (DataRow rowML in dsPrimasMarshLorant.Tables[0].Rows)
                                    {
                                        string desAseguradora = "";

                                        idPrimaWS = rowML["ID_PRIMA_WS"].ToString();
                                        idPaquete = rowML["ID_PAQUETE"].ToString();
                                        idPlazo = rowML["ID_PLAZO"].ToString();
                                        idAseguradora = rowML["ID_ASEGURADORA"].ToString();

                                        switch (idAseguradora)
                                        {
                                            case "16":
                                                desAseguradora = "HDI SEGUROS";
                                                break;
                                            case "17":
                                                desAseguradora = "ATLAS";
                                                break;
                                            case "18":
                                                desAseguradora = "MAPFRE";
                                                break;
                                            case "19":
                                                desAseguradora = "CHUBB";
                                                break;
                                            default:
                                                break;
                                        }

                                        foreach (XmlNode nodeCotizacion in node.ChildNodes)
                                        {
                                            if (nodeCotizacion.Name.ToString() == "COTIZACION")
                                            {
                                                string paquete = nodeCotizacion.SelectSingleNode("ns7:ID_PAQUETE", xmlns).InnerText;
                                                string plazo = nodeCotizacion.SelectSingleNode("ns7:ID_PLAZO", xmlns).InnerText;
                                                string aseguradora = nodeCotizacion.SelectSingleNode("ns7:ASEGURADORA", xmlns).InnerText;
                                                string primaTotal = nodeCotizacion.SelectSingleNode("ns7:PRIMA_x0020_TOTAL", xmlns).InnerText;
                                                string cotizacionWS = nodeCotizacion.SelectSingleNode("ns7:ID_COTIZACION", xmlns).InnerText;

                                                if (paquete.Equals(idPaquete) && plazo.Equals(idPlazo) && aseguradora.Equals(desAseguradora))
                                                {
                                                    if (Convert.ToDecimal(primaTotal) > 0 && Convert.ToInt32(cotizacionWS) > 0)
                                                    {
                                                        sql =       " UPDATE BD_PRIMA_LORANT_WS";
                                                        sql = sql + " SET";
                                                        sql = sql + "     PRIMA_TOTAL = " + primaTotal;
                                                        sql = sql + "   , COTIZACION = " + cotizacionWS;
                                                        sql = sql + "   , txtResponse = '" + txtResponse.Replace("'", "''");
                                                        sql = sql + "   , FEC_REGISTRO = GETDATE()";
                                                        sql = sql + " WHERE ID_PRIMA_WS = 0" + idPrimaWS;

                                                        result = true;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                sql = "UPDATE BD_PRIMA_LORANT_WS SET ERROR = '" + error + "' ,RESPONSE = '" + txtResponse.Replace("'", "''") + "',FEC_REGISTRO = GETDATE() WHERE ID_PRIMA_WS = 0" + idPrimaWS;
                                DbContext.executeQuery(sql);
                            }
                        }
                    }
                }
            }

            return result;
        }

        public string HttpPostRequest(string url, string txtRequest)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Ssl3;

            string txtResponse = "";

            HttpWebRequest myHttpWebRequest = (HttpWebRequest)HttpWebRequest.Create(url);

            byte[] data = Encoding.ASCII.GetBytes(txtRequest);
            
            myHttpWebRequest.Method = "POST";
            myHttpWebRequest.ContentType = "text/xml;charset=UTF-8";
            myHttpWebRequest.Headers.Add("SOAPAction", "http://tempuri.org/lmscover_serv1/Service1/Cotiza_XML");
            myHttpWebRequest.Timeout = 120000;

            using (Stream requestStream = myHttpWebRequest.GetRequestStream())
            {
                requestStream.Write(data, 0, data.Length);
                requestStream.Close();
            }

            HttpWebResponse myHttpWebResponse = (HttpWebResponse)myHttpWebRequest.GetResponse();

            if (myHttpWebResponse.StatusCode == HttpStatusCode.OK)
            {
                using (Stream responseStream = myHttpWebResponse.GetResponseStream())
                {
                    using (StreamReader reader = new StreamReader(responseStream))
                    {
                        txtResponse = reader.ReadToEnd();

                        reader.Close();
                    }
                }
            }

            myHttpWebResponse.Close();

            return txtResponse;
        }

        public static XmlNamespaceManager getAllNamespaces(XmlDocument xDoc)
        {
            XmlNamespaceManager xmlns = new XmlNamespaceManager(xDoc.NameTable);

            int count = 6;

            IDictionary<string, string> localNamespaces = null;
            XPathNavigator xNav = xDoc.CreateNavigator();
            while (xNav.MoveToFollowing(XPathNodeType.Element))
            {
                localNamespaces = xNav.GetNamespacesInScope(XmlNamespaceScope.Local);
                foreach (var localNamespace in localNamespaces)
                {
                    string prefix = localNamespace.Key;
                    if (string.IsNullOrEmpty(prefix))
                    {
                        prefix = Constants.DEFAULT_XMLNS + count.ToString();
                        count++;
                    }

                    xmlns.AddNamespace(prefix, localNamespace.Value);
                }
            }

            return xmlns;
        }
    }
}
