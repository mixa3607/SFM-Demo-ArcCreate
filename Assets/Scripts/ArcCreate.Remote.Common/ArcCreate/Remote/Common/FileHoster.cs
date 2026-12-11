using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading;
using UnityEngine;

namespace ArcCreate.Remote.Common
{
	/// <summary>Minimal HTTP file server that streams files resolved by an IFileProvider on a background thread for a configured port.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-22-40-809Z-676748d3", Notes = 0)]
	public class FileHoster : IDisposable
	{
		/// <summary>Maps file extensions to HTTP Content-Type values, falling back to application/octet-stream for unknown types.</summary>
		private static readonly IDictionary<string, string> MimeTypeMappings = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
		{
			{ ".asf", "video/x-ms-asf" },
			{ ".asx", "video/x-ms-asf" },
			{ ".avi", "video/x-msvideo" },
			{ ".bin", "application/octet-stream" },
			{ ".cco", "application/x-cocoa" },
			{ ".crt", "application/x-x509-ca-cert" },
			{ ".css", "text/css" },
			{ ".deb", "application/octet-stream" },
			{ ".der", "application/x-x509-ca-cert" },
			{ ".dll", "application/octet-stream" },
			{ ".dmg", "application/octet-stream" },
			{ ".ear", "application/java-archive" },
			{ ".eot", "application/octet-stream" },
			{ ".exe", "application/octet-stream" },
			{ ".flv", "video/x-flv" },
			{ ".gif", "image/gif" },
			{ ".hqx", "application/mac-binhex40" },
			{ ".htc", "text/x-component" },
			{ ".htm", "text/html" },
			{ ".html", "text/html" },
			{ ".ico", "image/x-icon" },
			{ ".img", "application/octet-stream" },
			{ ".iso", "application/octet-stream" },
			{ ".jar", "application/java-archive" },
			{ ".jardiff", "application/x-java-archive-diff" },
			{ ".jng", "image/x-jng" },
			{ ".jnlp", "application/x-java-jnlp-file" },
			{ ".jpeg", "image/jpeg" },
			{ ".jpg", "image/jpeg" },
			{ ".js", "application/x-javascript" },
			{ ".mml", "text/mathml" },
			{ ".mng", "video/x-mng" },
			{ ".mov", "video/quicktime" },
			{ ".mp3", "audio/mpeg" },
			{ ".mpeg", "video/mpeg" },
			{ ".mpg", "video/mpeg" },
			{ ".msi", "application/octet-stream" },
			{ ".msm", "application/octet-stream" },
			{ ".msp", "application/octet-stream" },
			{ ".pdb", "application/x-pilot" },
			{ ".pdf", "application/pdf" },
			{ ".pem", "application/x-x509-ca-cert" },
			{ ".pl", "application/x-perl" },
			{ ".pm", "application/x-perl" },
			{ ".png", "image/png" },
			{ ".prc", "application/x-pilot" },
			{ ".ra", "audio/x-realaudio" },
			{ ".rar", "application/x-rar-compressed" },
			{ ".rpm", "application/x-redhat-package-manager" },
			{ ".rss", "text/xml" },
			{ ".run", "application/x-makeself" },
			{ ".sea", "application/x-sea" },
			{ ".shtml", "text/html" },
			{ ".sit", "application/x-stuffit" },
			{ ".swf", "application/x-shockwave-flash" },
			{ ".tcl", "application/x-tcl" },
			{ ".tk", "application/x-tcl" },
			{ ".txt", "text/plain" },
			{ ".war", "application/java-archive" },
			{ ".wbmp", "image/vnd.wap.wbmp" },
			{ ".wmv", "video/x-ms-wmv" },
			{ ".xml", "text/xml" },
			{ ".xpi", "application/x-xpinstall" },
			{ ".zip", "application/zip" }
		};
	
		private readonly int provideOnPort;
	
		/// <summary>Listener created and accessed only on the server thread once the thread starts.</summary>
		private HttpListener listener;
	
		private readonly Thread serverThread;
	
		private readonly IFileProvider fileProvider;
	
		/// <summary>Size in bytes of the chunk buffer used when copying file contents into the response stream.</summary>
		private readonly int bufferSize;
	
		public bool IsRunning { get; private set; }
	
		public FileHoster(int provideOnPort, IFileProvider fileProvider, int bufferSize = 1024)
		{
			this.provideOnPort = provideOnPort;
			this.fileProvider = fileProvider;
			this.bufferSize = bufferSize;
			ThreadStart start = Listen;
			serverThread = new Thread(start);
			serverThread.Start();
			IsRunning = true;
		}
	
		/// <summary>Aborts the background server thread, stops the listener, and marks the hoster as no longer running.</summary>
		public void Dispose()
		{
			serverThread.Abort();
			listener.Stop();
			IsRunning = false;
		}
	
		private void Listen()
		{
			listener = new HttpListener();
			string uriPrefix = "http://*:" + provideOnPort.ToString() + "/";
			listener.Prefixes.Add(uriPrefix);
			listener.Start();
			while (true)
			{
				HttpListenerContext context = listener.GetContext();
				Process(context);
			}
		}
	
		/// <summary>Streams the requested file through the provider with its MIME type, returning 404 when the file is missing and 500 on other errors.</summary>
		private void Process(HttpListenerContext context)
		{
			string absolutePath = context.Request.Url.AbsolutePath;
			string message = "Received HTTP request for: " + absolutePath;
			Debug.Log(message);
			string path = absolutePath.Substring(1);
			try
			{
				using (Stream stream = fileProvider.RespondToFileRequest(path, out string extension))
				{
					byte[] buffer = new byte[bufferSize];
					HttpListenerResponse response = context.Response;
					string contentType = (MimeTypeMappings.TryGetValue(extension, out string value) ? value : "application/octet-stream");
					response.ContentType = contentType;
					context.Response.ContentLength64 = stream.Length;
					context.Response.AddHeader("Date", DateTime.Now.ToString("r"));
					context.Response.AddHeader("Last-Modified", DateTime.Now.ToString("r"));
					context.Response.StatusCode = 200;
					int read;
					while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
					{
						context.Response.OutputStream.Write(buffer, 0, read);
					}
				}
				context.Response.OutputStream.Flush();
				context.Response.OutputStream.Close();
			}
			catch (FileNotFoundException)
			{
				context.Response.StatusCode = 404;
				context.Response.OutputStream.Close();
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
				context.Response.StatusCode = 500;
				context.Response.OutputStream.Close();
			}
		}
	}
	
}