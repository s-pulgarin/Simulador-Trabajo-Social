# Encargo Codex — Prueba PlayMode de presentación de diálogo (médico, conversación de referencia)

Solo C# de pruebas en `Assets/_Game/Tests/PlayMode/DialoguePresentationTests.cs` (nuevo). Lee `PlayModeDriver.cs` y `PhysicalInteractionTests.cs` para reutilizar el driver (teclado real vía Input System, `Presenter<T>()`, `WaitForModal`, `Wait`, `Texts`, `DoPhysical`/`PressInteraction` si existen). No tocar producción ni otras pruebas; no puedes compilar.

Prueba `DoctorConversationPresentsTypewriterOptionsAndClosesWithKeyboard` (UnityTest, controlador real, sin atajos al estado):
1. Inicia el caso y abre la acción INV02 con el médico (flujo físico o `driver.Do("INV02")`, lo que ya haga estable otras pruebas).
2. El primer nodo `MED_001` muestra «Buenos días, ¿en qué le puedo ayudar?»: justo tras abrir, el texto visible es parcial (TMP `maxVisibleCharacters < characterCount`) y NO hay botones de opción interactivos/visibles; tras completar (sin pulsar nada, esperar con timeout 20 s reales) aparecen las opciones.
3. En un nodo siguiente (tras elegir la opción 1 con la tecla numérica `1`, que SOLO funciona cuando hay opciones visibles): verifica que pulsar `1` mientras el texto aún se escribe NO elige respuesta (el `ActiveNodeId` no cambia) y que `Espacio` completa el texto sin elegir; luego `1` sí elige.
4. Mantener `Espacio` pulsado durante el cambio de nodo no recorre intervenciones consecutivas (el texto del nodo siguiente sigue parcial tras la transición hasta soltar y volver a pulsar).
5. Navega `MED_001_R01` → `MED_002` → `MED_002_R03` (despedida) → `BYE` con auto FIN: aparece «Continuar»; la pulsación fresca de `Espacio` cierra la conversación (`ActiveDialogueId` nulo) y NO suma minutos simulados adicionales respecto al coste de INV02 (20).
6. Tras cerrar, la conversación en reentrada (`MED_009`) existe: vuelve a abrir INV02 y comprueba `ViewModel.IsReentry`/nodo `MED_009` y que la opción «Nada más, doctor. Gracias.» existe.
Si algo no se puede automatizar con el driver (p. ej. leer `maxVisibleCharacters`), compruébalo con reflexión sobre `DialoguePresenter` o expón el dato mínimo por un propiedad `internal` solo si es imprescindible y avísalo en el informe. Informe final breve: archivos y supuestos.
