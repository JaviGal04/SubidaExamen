import { type ProductoInterface } from "../Interfaces/ProductInterface";

export interface CarritoItem {
  producto: ProductoInterface;
  cantidad: number;
}

export const postSaleAction = async (
  clienteId: number,
  carrito: CarritoItem[]
) => {
  const payload = carrito.map((item) => ({
    DVNVENId: {
      VENCLIId: {
        CLIId: clienteId,
      },
    },
    DVNPROId: {
      PROId: item.producto.proId,
    },
    DVNCantidad: item.cantidad,
    DVNPrecioUnitario: item.producto.proPrecio,
  }));

  const response = await fetch("http://localhost:5187/Venta/post", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(payload),
  });

  if (!response.ok) {
    const error = await response.json();
    throw new Error(error.message || "Error al registrar la venta");
  }

  return response.json();
};
