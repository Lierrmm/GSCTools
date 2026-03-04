# GSC Static Analyzer

A fast, fully‑qualified, cross‑file static analysis engine for Call of Duty GSC scripts.
It builds an accurate call graph, detects unused and missing functions, resolves includes, and mirrors the MW2 script engine’s behaviour as closely as possible.

---

## ✨ Features

- **Fully‑qualified function resolution**
  Every function is identified as `namespace::name` (e.g. `maps\af_caves::main`), preventing collisions between scripts.

- **Accurate call graph generation**
  Supports:
  - normal calls
  - threaded calls
  - bare pointers (`::func`)
  - fully‑qualified calls (`maps\fx::main`)

- **Reachability analysis**
  Determines which functions are actually used, starting from real entry points (`main`, `init`).

- **Unused function detection**
  Flags functions that are never reachable from any entry point.

- **Missing function detection**
  Identifies calls to functions that do not exist in the project _and are not part of external includes or built‑ins_.

- **Builtin awareness**
  Built‑ins (`wait`, `waittill`, `endon`, `notify`, etc.) are recognised and excluded from missing/unused results.

- **Include resolution**
  Handles:
  - local includes
  - engine‑provided includes
  - external modules not present in the project folder

- **Namespace‑aware bare pointer resolution**
  Bare pointers (`::func`) are resolved to the current script’s namespace.

---

### Call Resolution

The analyzer resolves calls in the same order as the MW2 engine:

1. Fully‑qualified call
2. Local script
3. Included scripts
4. External engine scripts
5. Built‑ins

---

### Built‑ins

Built‑ins are stored as simple names (e.g. `waittill`) and never treated as missing or unused.

---

### Includes

Includes are parsed and their namespaces recorded.
Any function call whose namespace matches an external include is treated as **externally defined**, not missing.

Example:

```gsc
#include common_scripts\utility;

thread play_loopsound_in_space("fire", origin);
```

Even if `common_scripts/utility.gsc` is not in the project folder,
`common_scripts\utility::play_loopsound_in_space` is **not** flagged as missing.

---

## 📊 Output

The analyzer produces:

### **Reachable Functions**

All functions reachable from any `main` or `init`.

### **Unused Functions**

Declared functions that are never reached.

### **Missing Functions**

Calls to functions that:

- are not built‑ins
- are not declared in the project
- are not part of external includes

---

## 🧪 Example

Given:

```gsc
#include common_scripts\utility;

thread play_loopsound_in_space("fire", fx.origin);
thread steamroom_gate_setup();
```

The analyzer resolves:

```
common_scripts\utility::play_loopsound_in_space   → external include → OK
maps\af_caves::steamroom_gate_setup               → declared → OK
```
