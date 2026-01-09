import { type ClienteInterface } from "../Interfaces/ClienteInterface";

export const getClientes = async (): Promise<ClienteInterface[]> => {
  const url = "http://localhost:5187/Cliente/get";

  const req = await fetch(url);

  if (!req.ok) {
    throw new Error("Error al obtener cliente");
  }

  const data = await req.json();

  return data.oLista as ClienteInterface[];
};
