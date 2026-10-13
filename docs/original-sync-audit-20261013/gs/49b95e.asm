
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000049b95e:
  49b95e:	55                   	push   rbp
  49b95f:	48 89 e5             	mov    rbp,rsp
  49b962:	53                   	push   rbx
  49b963:	48 83 ec 18          	sub    rsp,0x18
  49b967:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  49b96b:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  49b96e:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  49b972:	0f 88 98 00 00 00    	js     49ba10
  49b978:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  49b97c:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  49b97f:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  49b982:	0f 8e 88 00 00 00    	jle    49ba10
  49b988:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  49b98c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49b98f:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  49b992:	48 98                	cdqe
  49b994:	48 c1 e0 03          	shl    rax,0x3
  49b998:	48 89 c1             	mov    rcx,rax
  49b99b:	48 c1 e1 04          	shl    rcx,0x4
  49b99f:	48 01 c8             	add    rax,rcx
  49b9a2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49b9a6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  49b9a9:	48 85 c0             	test   rax,rax
  49b9ac:	74 58                	je     49ba06
  49b9ae:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  49b9b2:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49b9b5:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  49b9b8:	48 98                	cdqe
  49b9ba:	48 c1 e0 03          	shl    rax,0x3
  49b9be:	48 89 c1             	mov    rcx,rax
  49b9c1:	48 c1 e1 04          	shl    rcx,0x4
  49b9c5:	48 01 c8             	add    rax,rcx
  49b9c8:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49b9cc:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49b9cf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  49b9d3:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  49b9d6:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  49b9d9:	48 98                	cdqe
  49b9db:	48 c1 e0 03          	shl    rax,0x3
  49b9df:	48 89 c3             	mov    rbx,rax
  49b9e2:	48 c1 e3 04          	shl    rbx,0x4
  49b9e6:	48 01 d8             	add    rax,rbx
  49b9e9:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  49b9ed:	48 83 c0 08          	add    rax,0x8
  49b9f1:	48 89 d6             	mov    rsi,rdx
  49b9f4:	48 89 c7             	mov    rdi,rax
  49b9f7:	e8 78 b2 00 00       	call   4a6c74
  49b9fc:	85 c0                	test   eax,eax
  49b9fe:	0f 95 c0             	setne  al
  49ba01:	e9 a8 00 00 00       	jmp    49baae
  49ba06:	b8 00 00 00 00       	mov    eax,0x0
  49ba0b:	e9 9e 00 00 00       	jmp    49baae
  49ba10:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  49ba17:	eb 7b                	jmp    49ba94
  49ba19:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  49ba1d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49ba20:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  49ba23:	48 98                	cdqe
  49ba25:	48 c1 e0 03          	shl    rax,0x3
  49ba29:	48 89 c1             	mov    rcx,rax
  49ba2c:	48 c1 e1 04          	shl    rcx,0x4
  49ba30:	48 01 c8             	add    rax,rcx
  49ba33:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49ba37:	48 8b 00             	mov    rax,QWORD PTR [rax]
  49ba3a:	48 85 c0             	test   rax,rax
  49ba3d:	74 50                	je     49ba8f
  49ba3f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  49ba43:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49ba46:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  49ba49:	48 98                	cdqe
  49ba4b:	48 c1 e0 03          	shl    rax,0x3
  49ba4f:	48 89 c1             	mov    rcx,rax
  49ba52:	48 c1 e1 04          	shl    rcx,0x4
  49ba56:	48 01 c8             	add    rax,rcx
  49ba59:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49ba5d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49ba60:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  49ba64:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  49ba67:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  49ba6a:	48 98                	cdqe
  49ba6c:	48 c1 e0 03          	shl    rax,0x3
  49ba70:	48 89 c3             	mov    rbx,rax
  49ba73:	48 c1 e3 04          	shl    rbx,0x4
  49ba77:	48 01 d8             	add    rax,rbx
  49ba7a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  49ba7e:	48 83 c0 08          	add    rax,0x8
  49ba82:	48 89 d6             	mov    rsi,rdx
  49ba85:	48 89 c7             	mov    rdi,rax
  49ba88:	e8 e7 b1 00 00       	call   4a6c74
  49ba8d:	eb 01                	jmp    49ba90
  49ba8f:	90                   	nop
  49ba90:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  49ba94:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  49ba98:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  49ba9b:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  49ba9e:	0f 9f c0             	setg   al
  49baa1:	84 c0                	test   al,al
  49baa3:	0f 85 70 ff ff ff    	jne    49ba19
  49baa9:	b8 01 00 00 00       	mov    eax,0x1
  49baae:	48 83 c4 18          	add    rsp,0x18
  49bab2:	5b                   	pop    rbx
  49bab3:	c9                   	leave
  49bab4:	c3                   	ret
