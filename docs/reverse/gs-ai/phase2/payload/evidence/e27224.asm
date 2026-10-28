
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e27224:
  e27224:	55                   	push   rbp
  e27225:	48 89 e5             	mov    rbp,rsp
  e27228:	48 83 ec 10          	sub    rsp,0x10
  e2722c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  e27230:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  e27233:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  e27237:	75 0e                	jne    e27247
  e27239:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e2723d:	0f b6 40 38          	movzx  eax,BYTE PTR [rax+0x38]
  e27241:	0f be c0             	movsx  eax,al
  e27244:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  e27247:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e2724b:	c7 80 8c 00 00 00 02 	mov    DWORD PTR [rax+0x8c],0x2
  e27252:	00 00 00 
  e27255:	48 8b 05 6c 72 06 01 	mov    rax,QWORD PTR [rip+0x106726c]        # 1e8e4c8
  e2725c:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e2725f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e27263:	8b 80 cc 00 00 00    	mov    eax,DWORD PTR [rax+0xcc]
  e27269:	39 c2                	cmp    edx,eax
  e2726b:	7c 0c                	jl     e27279
  e2726d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e27271:	48 89 c7             	mov    rdi,rax
  e27274:	e8 1d eb ff ff       	call   e25d96
  e27279:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e2727d:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e27281:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e27284:	48 83 c0 18          	add    rax,0x18
  e27288:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e2728b:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  e2728f:	48 8b 4a 30          	mov    rcx,QWORD PTR [rdx+0x30]
  e27293:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  e27296:	be 47 00 00 00       	mov    esi,0x47
  e2729b:	48 89 cf             	mov    rdi,rcx
  e2729e:	ff d0                	call   rax
  e272a0:	85 c0                	test   eax,eax
  e272a2:	0f 9f c0             	setg   al
  e272a5:	84 c0                	test   al,al
  e272a7:	74 1c                	je     e272c5
  e272a9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e272ad:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e272b1:	48 8b 4d f8          	mov    rcx,QWORD PTR [rbp-0x8]
  e272b5:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  e272b8:	be 01 00 00 00       	mov    esi,0x1
  e272bd:	48 89 c7             	mov    rdi,rax
  e272c0:	e8 9b bf 87 ff       	call   6a3260
  e272c5:	c9                   	leave
  e272c6:	c3                   	ret
