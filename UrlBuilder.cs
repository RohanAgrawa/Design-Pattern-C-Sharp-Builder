using System.Text;
using System.Web;

namespace BuilderPattern;

public class UrlBuilder
{

    private string?  _host;
    private string? _port;
    private string? _path;
    private Dictionary<string, string> _query;
    private string? _scheme;

    public UrlBuilder() {
        _query = [];
    }

    public UrlBuilder Https()
    {
        _scheme = "https://";
        return this;
    }

    public UrlBuilder Host(string host)
    {
        _host = host;
        return this;
    }

    public UrlBuilder QueryParameters(Dictionary<string, string> query)
    {
        _query = query;
        return this;
    }

    public UrlBuilder Port(int port)
    {
        _port = ":" + port;
        return this;
    }

    public UrlBuilder Path(string path)
    {
        _path = path;
        return this;
    }
    public string Build()
    {
        StringBuilder query = new StringBuilder();

        if (string.IsNullOrEmpty(_host))
        {
            throw new ArgumentNullException("host");
        }
        if(_query.Count > 0)
        {
            var firstParam = true;

            foreach (var kv in _query)
            {
                if (firstParam)
                {
                    query.Append('?');
                    firstParam = false;
                }
                else
                {
                    query.Append('&');
                }
                query.Append($"{HttpUtility.UrlEncode(kv.Key)}={HttpUtility.UrlEncode(kv.Value)}");
            }
        }
        _scheme = string.IsNullOrEmpty(_scheme) ? "http://" : _scheme;
        _path = !string.IsNullOrEmpty(_path) && !_path.StartsWith('/') ? "/" + _path: _path;
        _port = string.IsNullOrEmpty(_port) ? string.Empty : _port;

        Url url = new()
        {
            Host = _host,
            Path = string.IsNullOrEmpty(_path) ? string.Empty : _path,
            Port = _port,
            Scheme = _scheme,
            Query = query.ToString(),
        };
        return url.BuildUrl();
    }

    private class Url
    {
        public required string Scheme { get; set; }
        public required string Host { get; set; }
        public required string Path { get; set; } 
        public required string Port {  get; set; }
        public required string Query {  get; set; }

        public string BuildUrl()
        {
            return Scheme + Host + Port + Path + Query;
        }
    }
}
