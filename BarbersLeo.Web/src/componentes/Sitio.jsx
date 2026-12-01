import { useState } from "react";

const paginas = [
  { id: "inicio", nombre: "Inicio" },
  { id: "carta", nombre: "Servicios" },
  { id: "equipo", nombre: "Equipo" }
];

export default function Sitio({ vista, onVista, children }) {
  const [abierto, setAbierto] = useState(false);

  function ir(id) {
    setAbierto(false);
    onVista(id);
  }

  return (
    <div className="sitio">
      <header className={abierto ? "tope abierto" : "tope"}>
        <button type="button" className="marca-sitio" onClick={() => ir("inicio")}>
          <span>BL</span>
          Barbers Leo
        </button>
        <button type="button" className="menu-boton" onClick={() => setAbierto((valor) => !valor)}>
          {abierto ? "Cerrar" : "Menú"}
        </button>
        <nav>
          {paginas.map((pagina) => (
            <button
              key={pagina.id}
              type="button"
              className={vista === pagina.id ? "enlace activo" : "enlace"}
              onClick={() => ir(pagina.id)}
            >
              {pagina.nombre}
            </button>
          ))}
        </nav>
        <button type="button" onClick={() => ir("ingreso")}>Entrar</button>
      </header>
      <main>{children}</main>
    </div>
  );
}
