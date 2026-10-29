
sha256-ecc288-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e09052 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1f45c>:
  e09052:	55                   	push   rbp
  e09053:	48 89 e5             	mov    rbp,rsp
  e09056:	41 55                	push   r13
  e09058:	41 54                	push   r12
  e0905a:	53                   	push   rbx
  e0905b:	48 83 ec 48          	sub    rsp,0x48
  e0905f:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  e09063:	48 89 75 a0          	mov    QWORD PTR [rbp-0x60],rsi
  e09067:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  e0906b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0906e:	48 83 c0 10          	add    rax,0x10
  e09072:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e09075:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  e09079:	48 89 d7             	mov    rdi,rdx
  e0907c:	ff d0                	call   rax
  e0907e:	85 c0                	test   eax,eax
  e09080:	0f 95 c0             	setne  al
  e09083:	84 c0                	test   al,al
  e09085:	0f 84 a7 0a 00 00    	je     e09b32 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1ff3c>
