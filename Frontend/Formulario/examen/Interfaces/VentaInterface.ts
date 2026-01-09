import { ProductoInterface } from "./ProductInterface";

export interface VentaInterface {
  venId: number;
  venFecha: string;
  venPROId: ProductoInterface;
}
