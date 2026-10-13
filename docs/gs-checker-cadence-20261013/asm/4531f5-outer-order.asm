; Static x86-64 source excerpt. ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf
; Original path and hashes: EVIDENCE_INDEX.json
  4531f5:	48 8b 85 b8 fe ff ff	mov    rax,QWORD PTR [rbp-0x148]
  4531fc:	48 89 c7	mov    rdi,rax
  4531ff:	e8 dc 04 00 00	call   4536e0
  453204:	48 8b 85 b8 fe ff ff	mov    rax,QWORD PTR [rbp-0x148]
  45320b:	48 05 88 00 00 00	add    rax,0x88
  453211:	48 89 c7	mov    rdi,rax
  453214:	e8 85 f7 b0 00	call   f6299e
  453219:	89 45 d0	mov    DWORD PTR [rbp-0x30],eax
  45321c:	8b 45 cc	mov    eax,DWORD PTR [rbp-0x34]
  45321f:	8b 55 d0	mov    edx,DWORD PTR [rbp-0x30]
  453222:	29 c2	sub    edx,eax
  453224:	8b 05 7a 98 b0 01	mov    eax,DWORD PTR [rip+0x1b0987a]        # 1f5caa4
  45322a:	8d 04 02	lea    eax,[rdx+rax*1]
  45322d:	89 05 71 98 b0 01	mov    DWORD PTR [rip+0x1b09871],eax        # 1f5caa4
  453233:	48 8b 85 b8 fe ff ff	mov    rax,QWORD PTR [rbp-0x148]
  45323a:	48 89 c7	mov    rdi,rax
  45323d:	e8 26 06 00 00	call   453868
  453242:	85 c0	test   eax,eax
  453244:	0f 95 c0	setne  al
  453247:	84 c0	test   al,al
  453249:	0f 84 1a 04 00 00	je     453669
