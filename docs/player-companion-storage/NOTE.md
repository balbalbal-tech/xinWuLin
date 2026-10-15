# Actual Player companion storage construction

Static source: SO2GameSvrD.unpacked.elf, SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. ELF was disassembled, never executed. Adjacent exported symbol labels in objdump are not function names; exact instruction addresses are authoritative.

4D911B..4D9128 passes P+5B20 to 5100AC. 5100BC supplies null to 510110. Exact stores, in original order: byte+0D=0; byte+0E=1; DWORD+04=0; DWORD+00=0; DWORD+08=0; byte+0C=FF; QWORD+10=null; caller byte+18=0; DWORD+1C=0. The actual owned Player byte store now receives these operations on admission. Padding +0F/+19..1B is not touched and remains unknown. Existing synthetic duplicate P+5B20/P+5B24 zeros were removed from the later observation loop.

Companion now reads actual P+5B2C for canonical Players. Legacy idle-only projection retains its explicit compatibility value and provides no canonical raw storage. No new reader may use that legacy value as source evidence.

The replacement Player lease constructor used for bounded map transfer does not invoke construction. Thus companion storage belongs to persistent Player data, not map membership. Terminal retirement and fresh admission retain existing lifecycle behavior.

Immediate13 prefix order remains mandatory: inspect real N+138; resolve actual Player through N+13C and shared Player lookup; read actual P+5B2C. FF returns before P+5B24. Unknown first byte must throw; P+5B24=0 cannot excuse an earlier unknown byte. A second non-FF byte comparison uses signed AL > 3, so 80..FE are not the positive >3 shortcut. This constructor closes the original missing FF producer but does not itself execute stop or authorize metric moving transfers.

Initialization status: NEW mobile N+138=200 is explicit; P+5B24=0 and P+5B2C=FF now have this source constructor; C2=0 originates in fresh attribute zeroing. The finite setter's changed flag2/publication branch and active-companion business remain unsupported until recovered; no empty callback claims execution.
