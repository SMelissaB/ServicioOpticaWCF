# ServicioOpticaWCF

Servicio WCF (.NET Framework 4.7.2) basado en el sistema **OpticaPrecisa**, con la misma estructura
que `OpticaPrecisa_ClientesWCF`: interfaz `[ServiceContract]`, DTOs `[DataContract]`, lista estática de datos de prueba y `.svc`.

**3 operaciones, todas con un método equivalente en el repositorio OpticaPrecisa:**

| Operación WCF | Método del repositorio |
|---|---|
| `ListarProductos` | `ProductoService.ObtenerProductosAsync` |
| `ConsultarVentaPorId` | `VentaService.ObtenerPorIdAsync` |
| `RegistrarVenta` | `VentaService.RegistrarVentaAsync` + `VentaDatos.RegistrarVentaAsync` |

Datos de prueba = sección 9 de `DB/DB_OpticaPrecisa.sql`.
**Endpoints:** `…/ServicioOptica.svc/basico` (basicHttpBinding) y `…/ServicioOptica.svc/seguro` (wsHttpBinding). WSDL: `…/ServicioOptica.svc?wsdl`.

## Cómo ejecutar
1. Abrir `ServicioOpticaWCF.sln` en Visual Studio 2022 (carga de trabajo "Desarrollo ASP.NET y web" + componente WCF).
2. Clic derecho en `ServicioOptica.svc` > *Establecer como página de inicio* > **F5**.
3. Probar con los casos de `Evidencias/GUIA_PRUEBAS_WCF_TEST_CLIENT.txt` y guardar las capturas en `Evidencias/`.
