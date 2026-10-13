
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004dbfcc:
  4dbfcc:	55                   	push   rbp
  4dbfcd:	48 89 e5             	mov    rbp,rsp
  4dbfd0:	53                   	push   rbx
  4dbfd1:	48 83 ec 18          	sub    rsp,0x18
  4dbfd5:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4dbfd9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dbfdd:	48 89 c7             	mov    rdi,rax
  4dbfe0:	e8 63 65 00 00       	call   4e2548
  4dbfe5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dbfe9:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4dbfed:	48 8d 9a c8 51 00 00 	lea    rbx,[rdx+0x51c8]
  4dbff4:	41 b8 00 00 00 00    	mov    r8d,0x0
  4dbffa:	b9 00 00 00 00       	mov    ecx,0x0
  4dbfff:	48 89 c2             	mov    rdx,rax
  4dc002:	be 03 00 00 00       	mov    esi,0x3
  4dc007:	48 89 df             	mov    rdi,rbx
  4dc00a:	e8 e7 54 32 00       	call   8014f6
  4dc00f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dc013:	ba 01 00 00 00       	mov    edx,0x1
  4dc018:	be 00 20 00 00       	mov    esi,0x2000
  4dc01d:	48 89 c7             	mov    rdi,rax
  4dc020:	e8 83 0e 00 00       	call   4dcea8
  4dc025:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dc029:	be 08 00 00 00       	mov    esi,0x8
  4dc02e:	48 89 c7             	mov    rdi,rax
  4dc031:	e8 82 89 ff ff       	call   4d49b8
  4dc036:	85 c0                	test   eax,eax
  4dc038:	75 22                	jne    4dc05c
  4dc03a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dc03e:	48 05 a8 03 00 00    	add    rax,0x3a8
  4dc044:	48 89 c7             	mov    rdi,rax
  4dc047:	e8 08 15 29 00       	call   76d554
  4dc04c:	25 00 08 00 00       	and    eax,0x800
  4dc051:	85 c0                	test   eax,eax
  4dc053:	74 07                	je     4dc05c
  4dc055:	b8 01 00 00 00       	mov    eax,0x1
  4dc05a:	eb 05                	jmp    4dc061
  4dc05c:	b8 00 00 00 00       	mov    eax,0x0
  4dc061:	84 c0                	test   al,al
  4dc063:	74 12                	je     4dc077
  4dc065:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dc069:	48 05 a8 03 00 00    	add    rax,0x3a8
  4dc06f:	48 89 c7             	mov    rdi,rax
  4dc072:	e8 ed 00 29 00       	call   76c164
  4dc077:	bf 00 00 00 00       	mov    edi,0x0
  4dc07c:	e8 57 f9 f6 ff       	call   44b9d8
  4dc081:	89 c2                	mov    edx,eax
  4dc083:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dc087:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  4dc08d:	89 d1                	mov    ecx,edx
  4dc08f:	ba 46 00 00 00       	mov    edx,0x46
  4dc094:	89 c6                	mov    esi,eax
  4dc096:	48 8b 05 4b 09 9b 01 	mov    rax,QWORD PTR [rip+0x19b094b]        # 1e8c9e8
  4dc09d:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  4dc0a4:	e8 d1 36 17 00       	call   64f77a
  4dc0a9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dc0ad:	be 00 00 00 00       	mov    esi,0x0
  4dc0b2:	48 89 c7             	mov    rdi,rax
  4dc0b5:	e8 d8 a8 00 00       	call   4e6992
  4dc0ba:	48 83 c4 18          	add    rsp,0x18
  4dc0be:	5b                   	pop    rbx
  4dc0bf:	c9                   	leave
  4dc0c0:	c3                   	ret
