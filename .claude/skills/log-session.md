---
name: log-session
description: Registra un resumen de la sesión actual en SESSIONS.md con tareas completadas, archivos modificados y próximos pasos.
---

# Log Session Skill

Lee el contexto de la conversación actual y actualiza el archivo `SESSIONS.md` con:
- Fecha actual
- Tareas realizadas en esta sesión
- Archivos modificados
- Decisiones importantes
- Próximos pasos

## Instrucciones

1. Lee el archivo `SESSIONS.md` para ver el formato existente
2. Identifica las tareas realizadas en esta conversación:
   - Qué archivos se crearon/modificaron
   - Qué problemas se resolvieron
   - Qué decisiones se tomaron
3. Añade una nueva entrada con la fecha de hoy (YYYY-MM-DD) siguiendo el template existente
4. Si ya existe una entrada para hoy, añade las nuevas tareas a esa entrada

## Formato de Entrada

```markdown
## YYYY-MM-DD

### Tareas Realizadas
- [Lista de tareas]

### Decisiones Importantes
- [Decisiones clave]

### Archivos Modificados
- [Lista de archivos]

### Próximos Pasos
- [Próximas acciones]

---
```

## Ejemplo de Uso

Usuario: /log-session

Claude debe:
1. Leer SESSIONS.md
2. Analizar la conversación actual
3. Añadir/actualizar la entrada del día
4. Confirmar la actualización
