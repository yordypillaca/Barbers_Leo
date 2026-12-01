import { useEffect, useState } from "react";
import { api, dinero, diasSemana } from "../api";

function coincide(nombre, extra, busqueda) {
  const texto = busqueda.trim().toLowerCase();
  if (!texto)
    return true;
  return nombre.toLowerCase().includes(texto) || String(extra || "").toLowerCase().includes(texto);
}

const pasos = [
  { numero: "01", titulo: "Elige el servicio", texto: "Revisa el precio y la duración antes de reservar." },
  { numero: "02", titulo: "Elige al barbero", texto: "Mira su especialidad y el horario en que atiende." },
  { numero: "03", titulo: "Reserva el sillón", texto: "Elige el día y la hora con tu barbero." }
];

export default function Inicio({ onIr }) {
  const [servicios, setServicios] = useState([]);
  const [estilistas, setEstilistas] = useState([]);
  const [busqueda, setBusqueda] = useState("");

  useEffect(() => {
    api("/api/servicios").then(setServicios).catch(() => {});
    api("/api/estilistas").then(setEstilistas).catch(() => {});
  }, []);

  return (
    <section className="casa">
      <div className="hero">
        <p className="sobre">Barbería</p>
        <h1>Cortes, barba y color.</h1>
        <p>Reserva tu servicio, tu barbero y tu hora. Abrimos de lunes a sábado, de 09:00 a 19:00.</p>
        <div className="acciones">
          <button type="button" onClick={() => onIr("carta")}>Ver servicios</button>
          <button type="button" className="secundario claro" onClick={() => onIr("citas")}>Reservar</button>
        </div>
      </div>

      <div className="pasos">
        {pasos.map((paso) => (
          <article key={paso.numero}>
            <span>{paso.numero}</span>
            <h2>{paso.titulo}</h2>
            <p>{paso.texto}</p>
          </article>
        ))}
      </div>

      <div className="filtros buscar-inicio">
        <label className="buscador">Buscar
          <input value={busqueda} onChange={(e) => setBusqueda(e.target.value)} placeholder="Servicio o barbero" />
        </label>
        {busqueda && <button type="button" className="secundario" onClick={() => setBusqueda("")}>Limpiar</button>}
      </div>

      <header className="cabecera fila">
        <div>
          <p className="sobre">Servicios</p>
          <h2>Lo que hacemos</h2>
        </div>
        <button type="button" className="secundario" onClick={() => onIr("carta")}>Ver todos</button>
      </header>
      <div className="vitrina">
        {servicios.filter((servicio) => coincide(servicio.nombre, servicio.descripcion, busqueda)).map((servicio) => (
          <article key={servicio.id} className="producto" onClick={() => onIr("citas", { servicioId: servicio.id, servicioNombre: servicio.nombre })}>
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
            </div>
          </article>
        ))}
      </div>
      {busqueda.trim() && servicios.filter((servicio) => coincide(servicio.nombre, servicio.descripcion, busqueda)).length === 0 && <p className="vacio">No hay servicios con esa búsqueda.</p>}

      <header className="cabecera fila">
        <div>
          <p className="sobre">Equipo</p>
          <h2>Barberos</h2>
        </div>
        <button type="button" className="secundario" onClick={() => onIr("equipo")}>Ver horarios</button>
      </header>
      <div className="vitrina equipo-vitrina">
        {estilistas.filter((estilista) => coincide(estilista.nombre, estilista.especialidad, busqueda)).map((estilista) => (
          <article key={estilista.id} className="producto" onClick={() => onIr("equipo")}>
            <div className="producto-foto">
              {estilista.imagen
                ? <img src={estilista.imagen} alt="" />
                : <span>{estilista.nombre.slice(0, 1)}</span>}
            </div>
            <div className="producto-cuerpo">
              <h3>{estilista.nombre}</h3>
              <p>{estilista.especialidad}</p>
              <small>{diasSemana.filter((_, i) => estilista.horarios?.some((h) => h.diaSemana === i + 1)).join(" · ")}</small>
            </div>
          </article>
        ))}
      </div>
      {busqueda.trim() && estilistas.filter((estilista) => coincide(estilista.nombre, estilista.especialidad, busqueda)).length === 0 && <p className="vacio">No hay barberos con esa búsqueda.</p>}
    </section>
  );
}
