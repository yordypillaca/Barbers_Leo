import { useState } from "react";

const entradas = [
  { id: "inicio", nombre: "Inicio", roles: ["Cliente"] },
  { id: "carta", nombre: "Servicios", roles: ["Cliente"] },
  { id: "equipo", nombre: "Equipo", roles: ["Cliente"] },
  { id: "citas", nombre: "Citas", roles: ["Recepcionista", "Estilista", "Cliente"] },
  { id: "clientes", nombre: "Clientes", roles: ["Recepcionista"] },
  { id: "estilistas", nombre: "Estilistas", roles: ["Recepcionista"] },
  { id: "especialidades", nombre: "Especialidades", roles: ["Recepcionista"] },
  { id: "servicios", nombre: "Servicios", roles: ["Recepcionista"] },
  { id: "cuenta", nombre: "Mi cuenta", roles: ["Cliente"] },
  { id: "resumen", nombre: "Resumen", roles: ["Recepcionista", "Estilista", "Cliente"] }
];

export default function Marco({ sesion, vista, onVista, onSalir, children }) {
  const menu = entradas.filter((item) => item.roles.includes(sesion.rol));
  const [abierto, setAbierto] = useState(false);

  function ir(id) {
    setAbierto(false);
    onVista(id);
  }

  return (
    <div className={abierto ? "marco menu-abierto" : "marco"}>
      <aside>
        <div className="aside-tope">
          <div className="aside-marca">
            <p className="monograma">BL</p>
            <div>
              <p className="marca">Barbers Leo</p>
              <p className="lema">Cortes, barba y color</p>
            </div>
          </div>
          <button type="button" className="menu-boton" onClick={() => setAbierto((valor) => !valor)}>
            {abierto ? "Cerrar" : "Menú"}
          </button>
        </div>
        <nav>
          {menu.map((item) => (
            <button
              key={item.id}
              type="button"
              className={vista === item.id ? "nav activo" : "nav"}
              onClick={() => ir(item.id)}
            >
              {item.id === "resumen" && sesion.rol === "Cliente" ? "Historial" : item.nombre}
            </button>
          ))}
        </nav>
        <div className="sesion-caja">
          <p>{sesion.correo}</p>
          <span>{sesion.rol}</span>
          <button type="button" className="fantasma" onClick={onSalir}>Salir</button>
        </div>
      </aside>
      <main>{children}</main>
    </div>
  );
}
