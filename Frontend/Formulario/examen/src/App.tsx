import { useEffect, useState } from "react";
import { getProduct } from "../services/productService";
import { getClientes } from "../services/ClientService";
import { postSaleAction } from "../actions/PostSaleAction";
import { type ProductoInterface } from "../Interfaces/ProductInterface";
import { type ClienteInterface } from "../Interfaces/ClienteInterface";

interface CarritoItem {
  producto: ProductoInterface;
  cantidad: number;
}

const containerStyle: React.CSSProperties = {
  maxWidth: "900px",
  margin: "40px auto",
  fontFamily: "Arial, sans-serif",
};

const tableStyle: React.CSSProperties = {
  width: "100%",
  borderCollapse: "collapse",
  marginTop: "10px",
};

const thTdStyle: React.CSSProperties = {
  border: "1px solid #ccc",
  padding: "8px",
  textAlign: "left",
};

const buttonStyle: React.CSSProperties = {
  padding: "6px 12px",
  cursor: "pointer",
};

const sectionTitle: React.CSSProperties = {
  marginTop: "30px",
};

function App() {
  const [productos, setProductos] = useState<ProductoInterface[]>([]);
  const [clientes, setClientes] = useState<ClienteInterface[]>([]);
  const [clienteId, setClienteId] = useState<number | "">("");
  const [carrito, setCarrito] = useState<CarritoItem[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const loadData = async () => {
      try {
        setProductos(await getProduct());
        setClientes(await getClientes());
      } finally {
        setLoading(false);
      }
    };
    loadData();
  }, []);

  const agregarProducto = (producto: ProductoInterface) => {
    setCarrito((prev) => {
      const existe = prev.find(
        (item) => item.producto.proId === producto.proId
      );

      if (existe) {
        if (existe.cantidad >= producto.proStock) return prev;

        return prev.map((item) =>
          item.producto.proId === producto.proId
            ? { ...item, cantidad: item.cantidad + 1 }
            : item
        );
      }

      return [...prev, { producto, cantidad: 1 }];
    });
  };

  const quitarProducto = (proId: number) => {
    setCarrito((prev) =>
      prev
        .map((item) =>
          item.producto.proId === proId
            ? { ...item, cantidad: item.cantidad - 1 }
            : item
        )
        .filter((item) => item.cantidad > 0)
    );
  };

  const enviarVenta = async () => {
    if (!clienteId || carrito.length === 0) {
      alert("Seleccione un cliente y agregue productos");
      return;
    }

    try {
      const res = await postSaleAction(clienteId, carrito);
      alert(res.message);
      setCarrito([]);
    } catch (err: any) {
      alert(err.message);
    }
  };

  if (loading) return <p style={{ textAlign: "center" }}>Cargando...</p>;

  return (
    <div style={containerStyle}>
      <h2>Carrito de Ventas</h2>

      {/* CLIENTES */}
      <label>
        Cliente:
        <select
          style={{ marginLeft: "10px" }}
          value={clienteId}
          onChange={(e) => setClienteId(Number(e.target.value))}
        >
          <option value="">Seleccione</option>
          {clientes.map((c) => (
            <option key={c.cliId} value={c.cliId}>
              {c.cliNombre}
            </option>
          ))}
        </select>
      </label>

      {/* PRODUCTOS */}
      <h3 style={sectionTitle}>Productos</h3>
      <table style={tableStyle}>
        <thead>
          <tr>
            <th style={thTdStyle}>Nombre</th>
            <th style={thTdStyle}>Precio</th>
            <th style={thTdStyle}>Stock</th>
            <th style={thTdStyle}></th>
          </tr>
        </thead>
        <tbody>
          {productos.map((p) => (
            <tr key={p.proId}>
              <td style={thTdStyle}>{p.proNombre}</td>
              <td style={thTdStyle}>Q {p.proPrecio}</td>
              <td style={thTdStyle}>{p.proStock}</td>
              <td style={thTdStyle}>
                <button
                  style={buttonStyle}
                  onClick={() => agregarProducto(p)}
                  disabled={
                    carrito.find((i) => i.producto.proId === p.proId)
                      ?.cantidad === p.proStock
                  }
                >
                  Agregar
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      {/* CARRITO */}
      <h3 style={sectionTitle}>Carrito</h3>
      <table style={tableStyle}>
        <thead>
          <tr>
            <th style={thTdStyle}>Producto</th>
            <th style={thTdStyle}>Cantidad</th>
            <th style={thTdStyle}>Total</th>
            <th style={thTdStyle}></th>
          </tr>
        </thead>
        <tbody>
          {carrito.map((item) => (
            <tr key={item.producto.proId}>
              <td style={thTdStyle}>{item.producto.proNombre}</td>
              <td style={thTdStyle}>{item.cantidad}</td>
              <td style={thTdStyle}>
                Q {item.cantidad * item.producto.proPrecio}
              </td>
              <td style={thTdStyle}>
                <button
                  style={buttonStyle}
                  onClick={() => quitarProducto(item.producto.proId)}
                >
                  -
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      <button
        style={{ ...buttonStyle, marginTop: "20px" }}
        onClick={enviarVenta}
      >
        Confirmar Venta
      </button>
    </div>
  );
}

export default App;
