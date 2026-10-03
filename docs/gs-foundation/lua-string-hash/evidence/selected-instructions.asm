# Bounded original bytes. Nearby symbol+offset labels are not original function names.

# complete hash function

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8eacf <lua_dostring@@Base+0x518f>:
  f8eacf:	55                   	push   rbp
  f8ead0:	48 89 e5             	mov    rbp,rsp
  f8ead3:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8ead7:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f8eadb:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8eadf:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8eae3:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8eae7:	48 c1 e8 05          	shr    rax,0x5
  f8eaeb:	48 83 c8 01          	or     rax,0x1
  f8eaef:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8eaf3:	eb 35                	jmp    f8eb2a <lua_dostring@@Base+0x51ea>
  f8eaf5:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8eaf9:	48 89 c2             	mov    rdx,rax
  f8eafc:	48 c1 e2 05          	shl    rdx,0x5
  f8eb00:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8eb04:	48 c1 e8 02          	shr    rax,0x2
  f8eb08:	48 01 c2             	add    rdx,rax
  f8eb0b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8eb0f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f8eb12:	0f b6 c0             	movzx  eax,al
  f8eb15:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f8eb19:	48 31 45 f0          	xor    QWORD PTR [rbp-0x10],rax
  f8eb1d:	48 83 45 e8 01       	add    QWORD PTR [rbp-0x18],0x1
  f8eb22:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8eb26:	48 29 45 e0          	sub    QWORD PTR [rbp-0x20],rax
  f8eb2a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8eb2e:	48 3b 45 f8          	cmp    rax,QWORD PTR [rbp-0x8]
  f8eb32:	73 c1                	jae    f8eaf5 <lua_dostring@@Base+0x51b5>
  f8eb34:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8eb38:	c9                   	leave
  f8eb39:	c3                   	ret

# actual intern call uses supplied pointer and length

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8ed61 <lua_dostring@@Base+0x5421>:
  f8ed61:	55                   	push   rbp
  f8ed62:	48 89 e5             	mov    rbp,rsp
  f8ed65:	53                   	push   rbx
  f8ed66:	48 83 ec 48          	sub    rsp,0x48
  f8ed6a:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  f8ed6e:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  f8ed72:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  f8ed76:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f8ed7a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  f8ed7e:	48 89 d6             	mov    rsi,rdx
  f8ed81:	48 89 c7             	mov    rdi,rax
  f8ed84:	e8 46 fd ff ff       	call   f8eacf <lua_dostring@@Base+0x518f>
  f8ed89:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  f8ed8d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ed91:	89 c2                	mov    edx,eax
  f8ed93:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8ed97:	8b 40 58             	mov    eax,DWORD PTR [rax+0x58]
  f8ed9a:	83 e8 01             	sub    eax,0x1
  f8ed9d:	21 d0                	and    eax,edx
  f8ed9f:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax

# separate C-string wrapper computes length before intern

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f065 <lua_dostring@@Base+0x5725>:
  f8f065:	55                   	push   rbp
  f8f066:	48 89 e5             	mov    rbp,rsp
  f8f069:	48 83 ec 10          	sub    rsp,0x10
  f8f06d:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f8f071:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f8f075:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8f079:	48 89 c7             	mov    rdi,rax
  f8f07c:	e8 57 c3 4b ff       	call   44b3d8 <strlen@plt>
  f8f081:	48 89 c2             	mov    rdx,rax
  f8f084:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  f8f088:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f08c:	48 89 ce             	mov    rsi,rcx
  f8f08f:	48 89 c7             	mov    rdi,rax
  f8f092:	e8 ca fc ff ff       	call   f8ed61 <lua_dostring@@Base+0x5421>
  f8f097:	c9                   	leave
  f8f098:	c3                   	ret
