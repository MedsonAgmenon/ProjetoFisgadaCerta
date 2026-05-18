using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FisgadaCerta.Api.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    [Authorize]
    public class IAController : ControllerBase
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly IConfiguration _config;

        public IAController(IHttpClientFactory httpFactory, IConfiguration config)
        {
            _httpFactory = httpFactory;
            _config = config;
        }

        public class DicasPescaRequisicao
        {
            public string Nome { get; set; } = string.Empty;
            public string Nivel { get; set; } = "Iniciante";
        }

        [HttpPost("DicasPesca")]
        public async Task<ActionResult> GerarDicasPescaAsync([FromBody] DicasPescaRequisicao req)
        {
            var chave = _config["GroqApiKey"];
            if (string.IsNullOrEmpty(chave) || chave == "sua_chave_groq_aqui")
                return BadRequest("Chave do Groq não configurada no servidor.");

            var temas = new[]
            {
                "escolha de iscas e apetrecho",
                "técnicas de lançamento e posicionamento",
                "leitura do ambiente e comportamento dos peixes",
                "horários e condições climáticas ideais",
                "manutenção e cuidado com o equipamento",
                "espécies de peixes e suas preferências",
                "locais e pontos estratégicos de pesca",
                "montagem de linha e anzol",
                "pesca noturna e dicas de segurança",
                "conservação do pescado após a captura"
            };
            var tema = temas[new Random().Next(temas.Length)];

            var prompt = $@"Você é um especialista em pesca esportiva e amadora no Brasil.
O usuário se chama {req.Nome} e tem nível: {req.Nivel}.

Gere exatamente 3 dicas de pesca personalizadas para este perfil, focando no tema: {tema}.
As dicas devem ser práticas, específicas e diferentes entre si.
Responda SOMENTE com JSON válido, sem markdown, neste formato exato:
{{""dicas"":[{{""titulo"":""..."",""descricao"":""..."",""buscaYoutube"":""...""}}]}}

Onde buscaYoutube é uma frase curta em português para buscar um vídeo no YouTube.";

            var body = new
            {
                model = "llama-3.3-70b-versatile",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                },
                temperature = 1.0,
                max_tokens = 900
            };

            var http = _httpFactory.CreateClient();
            http.DefaultRequestHeaders.Add("Authorization", $"Bearer {chave}");

            var resposta = await http.PostAsync(
                "https://api.groq.com/openai/v1/chat/completions",
                new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json"));

            if (!resposta.IsSuccessStatusCode)
            {
                var erro = await resposta.Content.ReadAsStringAsync();
                return StatusCode((int)resposta.StatusCode, erro);
            }

            var json = await resposta.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var texto = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "{}";

            var limpo = texto.Replace("```json", "").Replace("```", "").Trim();
            using var dicasDoc = JsonDocument.Parse(limpo);
            return Ok(dicasDoc.RootElement.Clone());
        }
    }
}
