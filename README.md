# Sistema de Gestión de Solicitudes en C#

Autor: Enyel Jovier Torres Santana

Matrícula: 2025-0308

Asignatura: Programación Básica

Profesor: Gamalier Reyes del Carmen

## Descripción
Este proyecto es una aplicación de consola en C# que permite gestionar solicitudes de clientes en una empresa de servicios tecnológicos.

El sistema permite:
- Registrar solicitudes
- Mostrar todas las solicitudes
- Buscar solicitudes por ID
- Cambiar el estado de una solicitud

---

## Uso del enumerador

En este proyecto se utiliza un enumerador llamado EstadoSolicitud para representar los posibles estados de una solicitud.

```csharp
enum EstadoSolicitud
{
    Pendiente = 1,
    EnProceso,
    Completada,
    Cancelada
}
```

## ¿Por qué se usa enum?

El uso de enum permite:

-Evitar errores de escritura                                                    
-Limitar los estados a valores válidos                                    
-Mejorar la organización del código                                         
-Facilitar la validación    

## Capturas De Ejecucion

1.

<img width="404" height="364" alt="image" src="https://github.com/user-attachments/assets/ed8d6827-a178-4529-89ee-e491ef0479b8" />


2.

<img width="296" height="308" alt="image" src="https://github.com/user-attachments/assets/65ba835f-1d0c-4585-8553-cf5f3540915d" />


3.

<img width="336" height="381" alt="image" src="https://github.com/user-attachments/assets/cee8be52-0d33-4686-ba49-fb664febc7b5" />


4.

<img width="347" height="351" alt="image" src="https://github.com/user-attachments/assets/9d856389-a5ab-45ce-b69d-c11651019e4b" />


5.

<img width="398" height="286" alt="image" src="https://github.com/user-attachments/assets/a46e83bb-51a7-40ef-aa99-c131bb57b8fd" />




