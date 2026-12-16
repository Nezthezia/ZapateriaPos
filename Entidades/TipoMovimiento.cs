using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades
{
    public enum TipoMovimiento
    {
        Todos,
        Entrada,//Solamente sirve para rembolso y tambien surten
        Salida, //Casos de perdida pero no por venta(robo, etc)
        Ajuste, //Solamente se hace inventario y se necesita colocar la cantidad real
        Traspaso //Solamente cuando se pasan tenis de una sucursal a otra 
    }
}
