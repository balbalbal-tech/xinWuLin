; Static x86-64 source excerpt. ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf
; Original path and hashes: EVIDENCE_INDEX.json
  5aa0a4:	48 8b 45 a8	mov    rax,QWORD PTR [rbp-0x58]
  5aa0a8:	8b 90 e8 18 00 00	mov    edx,DWORD PTR [rax+0x18e8]
  5aa0ae:	48 8b 05 13 44 8e 01	mov    rax,QWORD PTR [rip+0x18e4413]        # 1e8e4c8
  5aa0b5:	8b 40 1c	mov    eax,DWORD PTR [rax+0x1c]
  5aa0b8:	39 c2	cmp    edx,eax
  5aa0ba:	0f 84 df 0d 00 00	je     5aae9f
  5aa0c0:	48 8b 05 01 44 8e 01	mov    rax,QWORD PTR [rip+0x18e4401]        # 1e8e4c8
  5aa0c7:	8b 50 1c	mov    edx,DWORD PTR [rax+0x1c]
  5aa0ca:	48 8b 45 a8	mov    rax,QWORD PTR [rbp-0x58]
  5aa0ce:	89 90 e8 18 00 00	mov    DWORD PTR [rax+0x18e8],edx
