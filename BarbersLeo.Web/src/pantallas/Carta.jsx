import { useEffect, useState } from "react";
import { api, dinero } from "../api";

export default function Carta({ onIr }) {
  const [servicios, setServicios] = useState([]);
  const [error, setError] = useState("");

  useEffect(() => {
    api("/api/servicios").then(setServicios).catch((e) => setError(e.message));
  }, []);

  return (
    <section>
      <header className="cabecera fila">
        <div>
          <p className="sobre">Barbería</p>
          <h1>Servicios</h1>
          <p className="bajada">Elige un servicio y reserva tu hora.</p>
        </div>
        <button type="button" onClick={() => onIr("citas")}>Reservar</button>
      </header>
      {error && <p className="error">{error}</p>}
      <div className="vitrina">
        {servicios.map((servicio) => (
          <article key={servicio.id} className="producto">
            <div className="producto-foto">
              {servicio.imagen
                ? <img src={servicio.imagen} alt="" />
                : <span>{servicio.nombre.slice(0, 1)}</span>}
            </div>
            <div className="producto-cuerpo">
              <h3>{servicio.nombre}</h3>
              <p>{servicio.descripcion || "Servicio de la casa"}</p>
              <div className="producto-pie">
                <strong>{dinero(servicio.precio)}</strong>
                <small>{servicio.duracionMinutos} min</small>
              </div>
              <button type="button" onClick={() => onIr("citas", { servicioId: servicio.id, servicioNombre: servicio.nombre })}>Reservar</button>
            </div>
          </article>
        ))}
      </div>
    </section>
  );
}
