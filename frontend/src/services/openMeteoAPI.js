// Lago de Furnas — Boa Esperança, MG
const LAT = -20.65;
const LON = -45.99;

const CODIGOS_CLIMA = {
  0:  { texto: 'Ensolarado',           emoji: '☀️'  },
  1:  { texto: 'Principalmente limpo', emoji: '🌤️' },
  2:  { texto: 'Parcialmente nublado', emoji: '⛅'  },
  3:  { texto: 'Nublado',              emoji: '☁️'  },
  45: { texto: 'Neblina',              emoji: '🌫️' },
  48: { texto: 'Neblina com geada',    emoji: '🌫️' },
  51: { texto: 'Garoa leve',           emoji: '🌦️' },
  53: { texto: 'Garoa moderada',       emoji: '🌦️' },
  55: { texto: 'Garoa intensa',        emoji: '🌧️' },
  61: { texto: 'Chuva leve',           emoji: '🌧️' },
  63: { texto: 'Chuva moderada',       emoji: '🌧️' },
  65: { texto: 'Chuva forte',          emoji: '🌧️' },
  80: { texto: 'Pancadas de chuva',    emoji: '🌦️' },
  81: { texto: 'Chuva com trovoada',   emoji: '⛈️' },
  82: { texto: 'Chuva intensa',        emoji: '🌧️' },
  95: { texto: 'Tempestade',           emoji: '⛈️' },
  96: { texto: 'Tempestade com granizo', emoji: '⛈️' },
  99: { texto: 'Tempestade forte',     emoji: '⛈️' },
};

function calcularFaseLua(dataObj) {
  const luaNova = new Date(2000, 0, 6);
  const dias = (dataObj - luaNova) / 86400000;
  const ciclo = 29.530588853;
  const fase = ((dias % ciclo) + ciclo) % ciclo;
  if (fase < 3.7)  return { nome: 'Lua Nova',         emoji: '🌑' };
  if (fase < 7.4)  return { nome: 'Quarto Crescente', emoji: '🌒' };
  if (fase < 11.1) return { nome: 'Crescente',         emoji: '🌓' };
  if (fase < 14.8) return { nome: 'Lua Cheia',         emoji: '🌕' };
  if (fase < 18.5) return { nome: 'Lua Minguante',     emoji: '🌖' };
  if (fase < 22.1) return { nome: 'Quarto Minguante',  emoji: '🌘' };
  return { nome: 'Lua Nova', emoji: '🌑' };
}

function calcularPesca(codigo, lua) {
  const tempestade = [95, 96, 99].includes(codigo);
  const chuva      = [61, 63, 65, 80, 81, 82].includes(codigo);
  const nublado    = [2, 3, 45, 48, 51, 53, 55].includes(codigo);
  const luaCheia   = lua.nome === 'Lua Cheia';
  const luaNova    = lua.nome === 'Lua Nova';

  if (tempestade) return { horario: 'Não recomendado', orientacao: 'Condições perigosas. Evite o lago.', score: 0 };
  if (chuva)      return { horario: '06h – 09h', orientacao: 'Peixes mais ativos próximos à margem durante a chuva leve.', score: 2 };
  if (nublado)    return { horario: '06h – 10h  |  15h – 18h', orientacao: 'Céu encoberto favorece peixes de superfície. Boa condição.', score: 3 };
  if (luaCheia)   return { horario: '05h – 08h  |  18h – 21h', orientacao: 'Lua cheia aumenta atividade noturna. Excelente para corvina.', score: 5 };
  if (luaNova)    return { horario: '05h30 – 08h  |  17h – 19h30', orientacao: 'Lua nova favorece tucunaré e dourado na superfície.', score: 4 };
  return { horario: '05h – 08h  |  17h – 19h', orientacao: 'Condição ideal. Aposte em iscas artificiais nas primeiras horas.', score: 4 };
}

export async function buscarPrevisaoSemana() {
  const url =
    `https://api.open-meteo.com/v1/forecast?latitude=${LAT}&longitude=${LON}` +
    `&daily=weathercode,temperature_2m_max,temperature_2m_min,windspeed_10m_max,precipitation_sum` +
    `&hourly=relativehumidity_2m` +
    `&timezone=America%2FSao_Paulo&forecast_days=7`;

  const res = await fetch(url);
  if (!res.ok) throw new Error(`Open-Meteo retornou ${res.status}`);
  const json = await res.json();

  const { daily, hourly } = json;

  return daily.time.map((dataStr, i) => {
    const dataObj   = new Date(dataStr + 'T12:00:00');
    const codigo    = daily.weathercode[i];
    const climaInfo = CODIGOS_CLIMA[codigo] ?? { texto: 'Variável', emoji: '🌡️' };
    const lua       = calcularFaseLua(dataObj);
    const pesca     = calcularPesca(codigo, lua);
    const umidade   = hourly.relativehumidity_2m[i * 24 + 12] ?? 0;

    return {
      dataStr,
      data:          dataObj,
      diaSemana:     dataObj.toLocaleDateString('pt-BR', { weekday: 'long' }),
      tempMin:       Math.round(daily.temperature_2m_min[i]),
      tempMax:       Math.round(daily.temperature_2m_max[i]),
      vento:         Math.round(daily.windspeed_10m_max[i]),
      precipitacao:  Math.round((daily.precipitation_sum[i] ?? 0) * 10) / 10,
      umidade:       Math.round(umidade),
      climaTexto:    climaInfo.texto,
      climaEmoji:    climaInfo.emoji,
      lua,
      pesca,
    };
  });
}
