
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004b3a3a:
  4b3a3a:	55                   	push   rbp
  4b3a3b:	48 89 e5             	mov    rbp,rsp
  4b3a3e:	48 83 c4 80          	add    rsp,0xffffffffffffff80
  4b3a42:	48 89 7d 88          	mov    QWORD PTR [rbp-0x78],rdi
  4b3a46:	48 89 75 80          	mov    QWORD PTR [rbp-0x80],rsi
  4b3a4a:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  4b3a51:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  4b3a55:	48 8d 45 90          	lea    rax,[rbp-0x70]
  4b3a59:	48 89 d6             	mov    rsi,rdx
  4b3a5c:	48 89 c7             	mov    rdi,rax
  4b3a5f:	e8 84 79 f9 ff       	call   44b3e8
  4b3a64:	48 8d 45 90          	lea    rax,[rbp-0x70]
  4b3a68:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4b3a6c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4b3a70:	be 3b 00 00 00       	mov    esi,0x3b
  4b3a75:	48 89 c7             	mov    rdi,rax
  4b3a78:	e8 4b 7b f9 ff       	call   44b5c8
  4b3a7d:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4b3a81:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  4b3a86:	0f 95 c0             	setne  al
  4b3a89:	84 c0                	test   al,al
  4b3a8b:	0f 84 9b 00 00 00    	je     4b3b2c
  4b3a91:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4b3a95:	c6 00 00             	mov    BYTE PTR [rax],0x0
  4b3a98:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4b3a9c:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4b3a9f:	3c 22                	cmp    al,0x22
  4b3aa1:	75 05                	jne    4b3aa8
  4b3aa3:	48 83 45 f0 01       	add    QWORD PTR [rbp-0x10],0x1
  4b3aa8:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4b3aac:	48 3b 45 e8          	cmp    rax,QWORD PTR [rbp-0x18]
  4b3ab0:	0f 83 a3 00 00 00    	jae    4b3b59
  4b3ab6:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4b3aba:	48 89 c7             	mov    rdi,rax
  4b3abd:	e8 d6 77 f9 ff       	call   44b298
  4b3ac2:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  4b3ac5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4b3ac9:	48 83 c0 01          	add    rax,0x1
  4b3acd:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4b3ad1:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4b3ad5:	48 89 c7             	mov    rdi,rax
  4b3ad8:	e8 fb 78 f9 ff       	call   44b3d8
  4b3add:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4b3ae0:	83 7d fc 07          	cmp    DWORD PTR [rbp-0x4],0x7
  4b3ae4:	0f 9e c0             	setle  al
  4b3ae7:	84 c0                	test   al,al
  4b3ae9:	74 6e                	je     4b3b59
  4b3aeb:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  4b3aee:	48 98                	cdqe
  4b3af0:	48 83 e8 01          	sub    rax,0x1
  4b3af4:	48 03 45 f0          	add    rax,QWORD PTR [rbp-0x10]
  4b3af8:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4b3afb:	3c 22                	cmp    al,0x22
  4b3afd:	75 10                	jne    4b3b0f
  4b3aff:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  4b3b02:	48 98                	cdqe
  4b3b04:	48 83 e8 01          	sub    rax,0x1
  4b3b08:	48 03 45 f0          	add    rax,QWORD PTR [rbp-0x10]
  4b3b0c:	c6 00 00             	mov    BYTE PTR [rax],0x0
  4b3b0f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4b3b13:	48 89 c7             	mov    rdi,rax
  4b3b16:	e8 7d 77 f9 ff       	call   44b298
  4b3b1b:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4b3b1e:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4b3b21:	c1 e0 10             	shl    eax,0x10
  4b3b24:	03 45 e0             	add    eax,DWORD PTR [rbp-0x20]
  4b3b27:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  4b3b2a:	eb 2d                	jmp    4b3b59
  4b3b2c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4b3b30:	48 89 c7             	mov    rdi,rax
  4b3b33:	e8 a0 78 f9 ff       	call   44b3d8
  4b3b38:	48 83 f8 07          	cmp    rax,0x7
  4b3b3c:	77 1b                	ja     4b3b59
  4b3b3e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4b3b42:	48 89 c7             	mov    rdi,rax
  4b3b45:	e8 4e 77 f9 ff       	call   44b298
  4b3b4a:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  4b3b4d:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  4b3b50:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4b3b53:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  4b3b56:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  4b3b59:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  4b3b5c:	c9                   	leave
  4b3b5d:	c3                   	ret
