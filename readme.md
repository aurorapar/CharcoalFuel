# Charcoal Fuel

### Adds integration to be able to create charcoal from items other than Firewood.

### This project uses Harmony MonkeyPatching to the base game files. Be wary of other use.

### Add attribute `firepitConstructable`, property `upSolid`, and set both values to `true`.

```json
[
  {
    "op": "addmerge",
    "path": "/attributes",
    "value": {
      "firepitConstructable": true
    },
    "file": "game:itemtypes/resource/stick.json",
    "side": "Server"
  },
  {
    "op": "addmerge",
    "path": "/behaviors/0/properties",
    "value": {
      "stackingCapacity": 32,
      "bulkTransferQuantity": 8,
      "burnHoursPerItem": 0.1,
      "collisionBox": { "x1": 0, "y1": 0, "z1": 0, "x2": 1, "y2": 0.25, "z2": 1 },
      "cbScaleYByLayer": 0.125,
      "upSolid": true
    },
    "file": "game:itemtypes/resource/stick.json",
    "side": "Server"
  }
]
```