# Sistema de Inventario - La Tiendita 

Sistema de inventario desarrollado en C# como proyecto final del curso.
Permite registrar productos, controlar stock y generar facturas de venta.

## Cómo ejecutar
1. Abrir la carpeta del proyecto en VS Code
2. Correr el archivo La_Tiendita.cs

## Manual de Usuario

### Cómo iniciar
Al abrir el sistema carga automáticamente los productos guardados
y muestra el menú principal con 7 opciones.

### Opción 1 - Registrar Producto
Escribe el nombre, precio y cantidad del producto.
El sistema avisa si el stock registrado es menor a 5 unidades.

### Opción 2 - Listar Productos
Muestra todos los productos con su nombre, precio y stock actual.
Si algún producto tiene menos de 5 unidades aparece "STOCK BAJO".

### Opción 3 - Actualizar Stock
Muestra la lista de productos y pide el número del producto a modificar.
Escribe la nueva cantidad y el sistema la actualiza.

### Opción 4 - Eliminar Producto
Muestra la lista y pide el número del producto a eliminar.
El producto se borra permanentemente del inventario.

### Opción 5 - Generar Factura
Muestra la lista de productos y un submenú con 3 opciones:
- **1. Agregar producto** → escribe el número del producto y la cantidad
- **2. Quitar producto** → elimina un producto que ya agregaste a la factura
- **3. Finalizar y cobrar** → imprime la factura con el total a pagar

> ⚠️ Importante: debes agregar al menos un producto antes de finalizar,
> si eliges cobrar sin agregar nada el sistema dirá "No hay productos en la factura".

### Opción 6 - Buscar Producto
Escribe parte del nombre del producto y el sistema muestra
todos los que coincidan con lo que escribiste.

### Opción 7 - Salir
Cierra el sistema y guarda automáticamente el inventario en inventario.txt
para que la próxima vez que abras el sistema los productos sigan ahí.

## Funcionalidades
- Registrar, listar, actualizar y eliminar productos
- Generar factura con total
- Buscar productos por nombre
- Alerta de stock bajo
- Guarda el inventario automáticamente en inventario.txt

---
🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌
Gracias profesor por la paciencia durante el curso, aprendí bastante.
Me ayudó mucho que explicara cómo usar GitHub, cómo enviar las clases
y por qué mi código a veces no pasaba los test correctamente.
También me gustó que nos enseñara a analizar mejor el código
y a concentrarnos más en entender lo que estamos escribiendo.
🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌

