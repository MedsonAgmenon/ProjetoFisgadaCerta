import { useState, useEffect } from 'react';
import { MdCloud, MdThermostat, MdWater, MdAir, MdFishingOutlined } from 'react-icons/md';
import NavbarUsuario from '../../../componentes/NavbarUsuario/NavbarUsuario';
import { buscarPrevisaoSemana } from '../../../services/openMeteoAPI';
import styles from './ClimaUsuario.module.css';

const SCORE_COR = ['#dc2626', '#dc2626', '#d97706', '#059669', '#0099cc', '#1B3D5C'];
const SCORE_LABEL = ['Evitar', 'Ruim', 'Regular', 'Boa', 'Muito boa', 'Excelente'];

function CardHoje({ dia }) {
  if (!dia) return null;
  return (
    <div className={styles.cardHoje}>
      <div className={styles.hojeEsquerda}>
        <p className={styles.hojeData}>
          {dia.diaSemana.charAt(0).toUpperCase() + dia.diaSemana.slice(1)},{' '}
          {dia.data.toLocaleDateString('pt-BR', { day: '2-digit', month: 'long' })}
        </p>
        <div className={styles.hojeEmoji}>{dia.climaEmoji}</div>
        <p className={styles.hojeClima}>{dia.climaTexto}</p>
        <div className={styles.hojeTemp}>
          <span className={styles.tempMax}>{dia.tempMax}°</span>
          <span className={styles.tempMin}>{dia.tempMin}°</span>
        </div>
      </div>

      <div className={styles.hojeDireita}>
        <div className={styles.hojeStats}>
          <div className={styles.stat}>
            <MdWater /> <span>{dia.umidade}%</span> <small>Umidade</small>
          </div>
          <div className={styles.stat}>
            <MdAir /> <span>{dia.vento} km/h</span> <small>Vento</small>
          </div>
          <div className={styles.stat}>
            <span style={{ fontSize: '1.2rem' }}>{dia.lua.emoji}</span>
            <span>{dia.lua.nome}</span>
            <small>Fase da Lua</small>
          </div>
          {dia.precipitacao > 0 && (
            <div className={styles.stat}>
              💧 <span>{dia.precipitacao} mm</span> <small>Precipitação</small>
            </div>
          )}
        </div>

        <div className={styles.pescaBox} style={{ borderColor: SCORE_COR[dia.pesca.score] }}>
          <div className={styles.pescaHeader}>
            <span style={{ fontSize: '1.1rem' }}>🎣</span>
            <span className={styles.pescaLabel}>Condição para pesca</span>
            <span className={styles.pescaScore} style={{ background: SCORE_COR[dia.pesca.score] }}>
              {SCORE_LABEL[dia.pesca.score]}
            </span>
          </div>
          <p className={styles.pescaHorario}>⏰ {dia.pesca.horario}</p>
          <p className={styles.pescaOrientacao}>{dia.pesca.orientacao}</p>
        </div>
      </div>
    </div>
  );
}

function CardDia({ dia, hoje, selecionado, onSelecionar }) {
  const isHoje = dia.dataStr === hoje;
  const isSelecionado = dia.dataStr === selecionado;
  return (
    <div
      className={`${styles.cardDia} ${isSelecionado ? styles.cardDiaAtivo : ''}`}
      onClick={() => onSelecionar(dia.dataStr)}
    >
      <p className={styles.diaNome}>
        {isHoje ? 'Hoje' : dia.diaSemana.slice(0, 3).charAt(0).toUpperCase() + dia.diaSemana.slice(1, 3)}
      </p>
      <p className={styles.diaData}>{dia.data.toLocaleDateString('pt-BR', { day: '2-digit', month: '2-digit' })}</p>
      <div className={styles.diaEmoji}>{dia.climaEmoji}</div>
      <div className={styles.diaTemps}>
        <span className={styles.tempMax}>{dia.tempMax}°</span>
        <span className={styles.tempMin}>{dia.tempMin}°</span>
      </div>
      <div className={styles.diaLua}>{dia.lua.emoji}</div>
      <div
        className={styles.diaScore}
        style={{ background: SCORE_COR[dia.pesca.score] }}
        title={`Pesca: ${SCORE_LABEL[dia.pesca.score]}`}
      >
        {SCORE_LABEL[dia.pesca.score]}
      </div>
    </div>
  );
}

function ClimaUsuario() {
  const [previsao, setPrevisao] = useState([]);
  const [carregando, setCarregando] = useState(true);
  const [erro, setErro] = useState('');
  const [datasSelecionada, setDataSelecionada] = useState(null);

  const hoje = new Date().toISOString().split('T')[0];

  useEffect(() => {
    buscarPrevisaoSemana()
      .then(dados => {
        setPrevisao(dados);
        setDataSelecionada(dados[0]?.dataStr || null);
      })
      .catch(() => setErro('Não foi possível carregar a previsão do tempo.'))
      .finally(() => setCarregando(false));
  }, []);

  const diaHoje = previsao.find(d => d.dataStr === datasSelecionada) || previsao[0] || null;

  return (
    <div className={styles.container}>
      <NavbarUsuario />
      <div className={styles.conteudo}>
        <div className={styles.header}>
          <div className={styles.iconBox}><MdCloud /></div>
          <div>
            <h2 className={styles.titulo}>Condições Climáticas</h2>
            <p className={styles.sub}>Previsão em tempo real — Lago de Furnas, MG</p>
          </div>
        </div>

        {carregando && <p className={styles.vazio}>Carregando previsão do tempo...</p>}
        {erro && <p className={styles.erro}>{erro}</p>}

        {!carregando && !erro && (
          <>
            <CardHoje dia={diaHoje} />

            <h3 className={styles.secaoTitulo}>Próximos 7 dias</h3>
            <div className={styles.semana}>
              {previsao.map(dia => (
                <CardDia
                  key={dia.dataStr}
                  dia={dia}
                  hoje={hoje}
                  selecionado={datasSelecionada}
                  onSelecionar={setDataSelecionada}
                />
              ))}
            </div>

            <p className={styles.fonte}>
              Dados fornecidos por <strong>Open-Meteo</strong> · Atualizados automaticamente
            </p>
          </>
        )}
      </div>
    </div>
  );
}

export default ClimaUsuario;
