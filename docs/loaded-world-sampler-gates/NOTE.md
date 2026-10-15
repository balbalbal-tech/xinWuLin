# Loaded normal-world sampler gates

Static source: World loop6D9762 reads World+C at6D9772, compares -1; then reads World+10 at6D9788, compares -1. Successful qualification calls6D8F02, loops actual region array, tests active region, and calls6CE6A4 at6D97FD with World+8 slot. These gate fields are not array slots.

Normal loader6DA5A6 stores the same map argument into World+C (6DA5DB) and World+10 (6DA5EB). Dynamic loader6DAD9C preserves original map/template at+10 (6DADF7); caller6E7C5A writes allocatedKey+0x10000 to+C after success (6E7D82/88). No dynamic loading is enabled here.

Actual BoundedPortal entry creation already receives a verified loaded New_MobileWorldRegionOwner. This patch retains that exact reference in MobileOrdinaryMapEntry and supplies its Descriptor.MapId to the two existing sampler gate inputs. The actual source chain is package-verified map_list/worldset/WOR -> successful limited normal world owner -> projected entry -> shared per-map sampler -> Visit gate checks. The two fixed maps therefore supply100/100 or105/105, while their slot and mobile InstGuid remain separate. Group construction rejects mixed or retired loaded owner references.

All actual sampler construction sites were inspected: MobileOrdinaryMapEntries constructs each crossmap ordinary sampler; Bootstrap's fallback has no typed loaded owner and retains its explicit fixture0/0. Non-projected entries likewise retain0/0. No type5 command, packet operand, scheduling, active-region policy or send scope changes. Fixed positive IDs and former0 both pass the existing -1-only gate; this closes provenance rather than changing current recipient selection.

The Host owns these immutable normal worlds until shutdown, and disposes ordinary entries before world ownership retires. The retained reference is construction provenance, not a new public numeric identity or dynamic world API. No three-value identity helper is added.

Validation: driver66492 exited naturally0; Debug build0 warnings/errors;22 actual Host checks passed. Independent candidate excludes all Tag2 code. Focused test constructs actual BoundedPortal and legacy EquipmentCrossMap Hosts, checks both actual samplers and exact world provenance, invokes their inactive Visit path, and checks world retirement. No listener or TCP client is started.
