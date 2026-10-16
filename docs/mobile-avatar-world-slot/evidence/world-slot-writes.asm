# Static ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf

/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004cac05 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xbb8b>:
  4cac05:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cac09:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  4cac0c:	89 50 74             	mov    DWORD PTR [rax+0x74],edx
  4cac0f:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  4cac13:	7e 25                	jle    4cac3a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xbbc0>
  4cac15:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cac19:	48 8b 15 48 33 9c 01 	mov    rdx,QWORD PTR [rip+0x19c3348]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  4cac20:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  4cac23:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  4cac26:	48 63 d2             	movsxd rdx,edx
  4cac29:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  4cac30:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  4cac34:	8b 52 0c             	mov    edx,DWORD PTR [rdx+0xc]
  4cac37:	89 50 70             	mov    DWORD PTR [rax+0x70],edx
  4cac3a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cac3e:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  4cac41:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx

/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000640c2b <_ZN11KResListSvrD1Ev@@Base+0x16a7b>:
  640c2b:	40 74 89             	rex je 640bb7 <_ZN11KResListSvrD1Ev@@Base+0x16a07>
  640c2e:	45 e0 48             	rex.RB loopne 640c79 <_ZN11KResListSvrD1Ev@@Base+0x16ac9>
  640c31:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  640c34:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  640c37:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  640c3a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  640c3e:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  640c41:	89 50 74             	mov    DWORD PTR [rax+0x74],edx
  640c44:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  640c47:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  640c4b:	89 50 70             	mov    DWORD PTR [rax+0x70],edx
  640c4e:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  640c51:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  640c55:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  640c58:	48 8b 05 09 d3 84 01 	mov    rax,QWORD PTR [rip+0x184d309]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640c5f:	48 8b 10             	mov    rdx,QWORD PTR [rax]
