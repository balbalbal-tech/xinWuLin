
/workspace/scratch/82170c2f696a/gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000064ab20:
  64ab20:	55                   	push   rbp
  64ab21:	48 89 e5             	mov    rbp,rsp
  64ab24:	48 83 ec 30          	sub    rsp,0x30
  64ab28:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  64ab2c:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  64ab30:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  64ab34:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  64ab38:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64ab3c:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  64ab40:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  64ab44:	48 8b 90 d8 00 00 00 	mov    rdx,QWORD PTR [rax+0xd8]
  64ab4b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64ab4f:	48 8b 80 d8 00 00 00 	mov    rax,QWORD PTR [rax+0xd8]
  64ab56:	48 89 c6             	mov    rsi,rax
  64ab59:	48 8b 05 68 39 84 01 	mov    rax,QWORD PTR [rip+0x1843968]        # 1e8e4c8
  64ab60:	48 8d b8 b0 2f 1a 00 	lea    rdi,[rax+0x1a2fb0]
  64ab67:	e8 ec f7 31 00       	call   96a358
  64ab6c:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  64ab6f:	83 7d fc 08          	cmp    DWORD PTR [rbp-0x4],0x8
  64ab73:	75 18                	jne    64ab8d
  64ab75:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64ab79:	8b 40 05             	mov    eax,DWORD PTR [rax+0x5]
  64ab7c:	89 c2                	mov    edx,eax
  64ab7e:	81 ca 00 00 00 20    	or     edx,0x20000000
  64ab84:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64ab88:	89 50 05             	mov    DWORD PTR [rax+0x5],edx
  64ab8b:	eb 1c                	jmp    64aba9
  64ab8d:	83 7d fc 04          	cmp    DWORD PTR [rbp-0x4],0x4
  64ab91:	75 16                	jne    64aba9
  64ab93:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64ab97:	8b 40 05             	mov    eax,DWORD PTR [rax+0x5]
  64ab9a:	89 c2                	mov    edx,eax
  64ab9c:	81 ca 00 00 00 40    	or     edx,0x40000000
  64aba2:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64aba6:	89 50 05             	mov    DWORD PTR [rax+0x5],edx
  64aba9:	c9                   	leave
  64abaa:	c3                   	ret
