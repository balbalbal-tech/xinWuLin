
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006ceffc:
  6ceffc:	55                   	push   rbp
  6ceffd:	48 89 e5             	mov    rbp,rsp
  6cf000:	48 83 ec 20          	sub    rsp,0x20
  6cf004:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6cf008:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  6cf00b:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  6cf00f:	0f 8e bb 00 00 00    	jle    6cf0d0
  6cf015:	48 8b 05 34 c2 7b 01 	mov    rax,QWORD PTR [rip+0x17bc234]        # 1e8b250
  6cf01c:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6cf01f:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  6cf022:	0f 8e a8 00 00 00    	jle    6cf0d0
  6cf028:	48 8b 05 99 f4 7b 01 	mov    rax,QWORD PTR [rip+0x17bf499]        # 1e8e4c8
  6cf02f:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6cf036:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6cf039:	89 d6                	mov    esi,edx
  6cf03b:	48 89 c7             	mov    rdi,rax
  6cf03e:	e8 eb c3 de ff       	call   4bb42e
  6cf043:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  6cf047:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cf04b:	8b 80 0c 01 00 00    	mov    eax,DWORD PTR [rax+0x10c]
  6cf051:	85 c0                	test   eax,eax
  6cf053:	75 5f                	jne    6cf0b4
  6cf055:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cf059:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  6cf05f:	83 f8 04             	cmp    eax,0x4
  6cf062:	75 20                	jne    6cf084
  6cf064:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cf068:	48 8d 90 f0 00 00 00 	lea    rdx,[rax+0xf0]
  6cf06f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6cf073:	48 83 c0 38          	add    rax,0x38
  6cf077:	48 89 d6             	mov    rsi,rdx
  6cf07a:	48 89 c7             	mov    rdi,rax
  6cf07d:	e8 8e 57 e0 ff       	call   4d4810
  6cf082:	eb 1e                	jmp    6cf0a2
  6cf084:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cf088:	48 8d 90 f0 00 00 00 	lea    rdx,[rax+0xf0]
  6cf08f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6cf093:	48 83 c0 08          	add    rax,0x8
  6cf097:	48 89 d6             	mov    rsi,rdx
  6cf09a:	48 89 c7             	mov    rdi,rax
  6cf09d:	e8 6e 57 e0 ff       	call   4d4810
  6cf0a2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cf0a6:	48 05 f0 00 00 00    	add    rax,0xf0
  6cf0ac:	48 89 c7             	mov    rdi,rax
  6cf0af:	e8 dc 94 00 00       	call   6d8590
  6cf0b4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cf0b8:	48 89 c7             	mov    rdi,rax
  6cf0bb:	e8 c8 95 00 00       	call   6d8688
  6cf0c0:	84 c0                	test   al,al
  6cf0c2:	74 0c                	je     6cf0d0
  6cf0c4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6cf0c8:	48 89 c7             	mov    rdi,rax
  6cf0cb:	e8 50 7d f0 ff       	call   5d6e20
  6cf0d0:	c9                   	leave
  6cf0d1:	c3                   	ret
