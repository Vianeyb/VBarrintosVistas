using System.Linq;
using System;
using System.Collections.Generic;



namespace BL
{
    public class Producto
    {
        public static ML.Result GetAll()
        {
            ML.Result result = new ML.Result();
            try{
                using(DL_EF.ProductosEntities conn = new DL_EF.ProductosEntities())
                {
                    var Productos = conn.ProductoGetAllViews.ToList();

                    if(Productos.Count >0)
                    {
                        result.Objects = new List<object>();

                        foreach (var producto in Productos)
                        {
                            ML.Producto product = new ML.Producto();
                            product.Marca = new ML.Marca();
                            product.Categoria = new ML.Categoria();

                            product.IdProducto = producto.IdProductos;
                            product.Nombre = producto.Nombre;
                            product.PrecioUnitario = Convert.ToDecimal( producto.PrecioUnitario);
                            product.Descripcion = producto.Descripcion;

                            product.Marca.Nombre = producto.Marca;
                            product.Categoria.Nombre = producto.Categoria;

                            result.Objects.Add(product);
                        }
                        result.Correct = true;

                    }
                    else
                    {
                        result.Correct = false;
                        result.ErroreMessage = "No se encontraron registros";
                    }
                }


            }catch(Exception ex)
            {
                result.Correct = false;
                result.ErroreMessage = ex.Message;
                result.Ex = ex;
                Console.WriteLine(ex);
            }
            return result;

        }

    }
}
