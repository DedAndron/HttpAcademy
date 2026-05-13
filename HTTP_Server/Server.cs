using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;

namespace HTTP_Server
{
    public class Server
    {
        readonly string _HOST = "http://127.0.0.1:7070/";
        public async Task RunServer()
        {
            HttpListener server = new HttpListener();
            server.Prefixes.Add(_HOST);
            server.Start();
            Console.WriteLine($"Server is running on {_HOST}");
            while (true)
            {
                try
                {
                    HttpListenerContext ctx = await server.GetContextAsync();
                    HttpListenerRequest req = ctx.Request;
                    HttpListenerResponse res = ctx.Response;
                    if (req.HttpMethod == "GET")
                    {
                        Console.WriteLine($"Request: {req.Url} {req.HttpMethod} {req.Url?.AbsolutePath}");
                        string? param = req.Url?.AbsolutePath;
                        if (param == null)
                        {
                            param = "/";
                            var queryString = req.QueryString;
                            if (queryString != null)
                            {
                                Console.WriteLine($"QUERY PARAMS : {queryString["login"]} {queryString["pwd"]}");
                            }
                        }
                        string root = Path.Combine(AppContext.BaseDirectory, "wwwroot");

                        string requestedFile = param.TrimStart('/');

                        if (string.IsNullOrEmpty(requestedFile))
                        {
                            requestedFile = "pages/index.html";
                        }

                        string fullPath = Path.Combine(root, requestedFile);

                        if (!File.Exists(fullPath))
                        {
                            string page = GetPageName(param);
                            fullPath = Path.Combine(root, "pages", page);
                        }

                        if (File.Exists(fullPath))
                        {
                            byte[] bytes = await File.ReadAllBytesAsync(fullPath);

                            string extension = Path.GetExtension(fullPath);

                            res.ContentType = extension switch
                            {
                                ".html" => "text/html; charset=utf-8",
                                ".css" => "text/css",
                                ".js" => "application/javascript",
                                ".png" => "image/png",
                                ".jpg" => "image/jpeg",
                                _ => "application/octet-stream"
                            };

                            res.ContentLength64 = bytes.Length;
                            res.StatusCode = 200;

                            using Stream stream = res.OutputStream;
                            await stream.WriteAsync(bytes);
                        }
                        else
                        {
                            res.StatusCode = 404;
                        }
                    }
                    if (req.HttpMethod == "POST" && req.Url.AbsolutePath == "/regist")
                    {
                        string root = Path.Combine(AppContext.BaseDirectory, "wwwroot");
                        using StreamReader reader = new StreamReader(req.InputStream);

                        string formData = await reader.ReadToEndAsync();

                        var parsed = HttpUtility.ParseQueryString(formData);

                        string login = parsed["login"];
                        string email = parsed["email"];
                        string password = parsed["password"];

                        bool success = false;

                        if (password.Length >= 6 &&
                            email.Contains("@") &&
                            login.Length >= 3)
                        {
                            success = true;
                        }

                        if (success)
                        {
                            MailMessage mail = new MailMessage();

                            mail.From = new MailAddress("zaharzecev@gmail.com");

                            mail.To.Add(email);

                            mail.Subject = "Регистрация успешна";

                            mail.Body =
                            $@"Здравствуйте, {login}!

                            Вы успешно зарегистрировались.";

                            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);

                            smtp.Credentials = new NetworkCredential(
                                "zaharzecev@gmail.com",
                                "uymtmvuszoeosruy"
                            );

                            smtp.EnableSsl = true;
                             
                            string successPage = Path.Combine(root, "pages", "regist-success.html");
                            if (File.Exists(successPage))
                            {
                                byte[] bytes = await File.ReadAllBytesAsync(successPage);
                                res.ContentType = "text/html; charset=utf-8";
                                res.ContentLength64 = bytes.Length;
                                using Stream stream = res.OutputStream;
                                await stream.WriteAsync(bytes);
                            }

                            await smtp.SendMailAsync(mail);
                            
                            res.StatusCode = 200;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        private string GetPageName(string param)
        {
            string result = param switch
            {
                "/contacts" => "contacts.html",
                "/about" => "about.html",
                "/groups/students" => "students.html",
                "/groups" => "group.html",
                "/regist" => "regist.html",
                "/regist-success" => "regist-success.html",
                "/" => "index.html",
                _ => "notfound.html"
            };
            return result;
        }
    }
}
