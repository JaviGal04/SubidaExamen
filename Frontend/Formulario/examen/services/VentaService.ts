import { VentaInterface } from "../Interfaces/VentaInterface";

export const getProduct = async (): Promise<VentaInterface[]> => {
  const url = "http://localhost:5187/Producto/get";

  const req = await fetch(url);

  if (!req.ok) {
    throw new Error("Error al obtener productos");
  }

  const data = await req.json();

  return data.oLista as VentaInterface[];
};
