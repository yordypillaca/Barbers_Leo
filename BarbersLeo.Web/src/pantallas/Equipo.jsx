import { useEffect, useState } from "react";
import { api, diasSemana } from "../api";

function hora(valor) {
  return String(valor).slice(0, 5);
}

export default function Equipo({ onIr }) {
  const [estilistas, setEstilistas] = useState([]);
  const [error, setError] = useState("");

  useEffect(() => {
    api("/api/estilistas").then(setEstilistas).catch((e) => setError(e.message));
  }, []);

  return (
    <section>
      <header className="cabecera fila">
        <div>
          <p className="sobre">Barbería</p>
          <h1>Equipo</h1>
          <p className="bajada">Elige al barbero según su especialidad y su horario.</p>
        </div>
        <button type="button" onClick={() => onIr("citas")}>Reservar</button>
      </header>
      {error && <p className="error">{error}</p>}
      <div className="equipo grande">
        {estilistas.map((estilista) => (
          <article key={estilista.id} className="barbero ficha">
            <div className="ficha-cabeza">
              {estilista.imagen
                ? <img className="retrato" src={estilista.imagen} alt="" />
                : <p className="monograma">{estilista.nombre.slice(0, 1)}</p>}
              <div>
                <h2>{estilista.nombre}</h2>
                <p>Especialidad en {estilista.especialidad.toLowerCase()}</p>
              </div>
            </div>
            <ul>
              {diasSemana.map((nombre, indice) => {
                const horario = estilista.horarios?.find((h) => h.diaSemana === indice + 1);
                return (
                  <li key={nombre}>
                    <span>{nombre}</span>
                    <strong>{horario ? `${hora(horario.horaInicio)} – ${hora(horario.horaFin)}` : "Cerrado"}</strong>
                  </li>
                );
              })}
            </ul>
          </article>
        ))}
      </div>
    </section>
  );
}
