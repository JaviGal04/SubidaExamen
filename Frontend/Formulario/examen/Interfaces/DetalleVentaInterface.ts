import { type ProductoInterface } from "./ProductInterface";
import { type VentaInterface } from "./VentaInterface";

export interface DetalleVentaInterface {
  DVNId: number;
  DVNVENId: VentaInterface;
  DVNPROId: ProductoInterface;
  DVNCantidad: number;
  DVNPrecioUnitario: number;
}
