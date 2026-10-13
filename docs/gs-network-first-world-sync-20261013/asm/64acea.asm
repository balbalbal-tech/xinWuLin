
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000064acea:
  64acea:	55                   	push   rbp
  64aceb:	48 89 e5             	mov    rbp,rsp
  64acee:	41 54                	push   r12
  64acf0:	53                   	push   rbx
  64acf1:	48 83 ec 40          	sub    rsp,0x40
  64acf5:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  64acf9:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  64acfd:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  64ad02:	0f 84 2b 01 00 00    	je     64ae33
  64ad08:	c6 45 d0 7e          	mov    BYTE PTR [rbp-0x30],0x7e
  64ad0c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64ad10:	48 89 c7             	mov    rdi,rax
  64ad13:	e8 b2 f1 e6 ff       	call   4b9eca
  64ad18:	89 45 d1             	mov    DWORD PTR [rbp-0x2f],eax
  64ad1b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64ad1f:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  64ad23:	48 83 c2 09          	add    rdx,0x9
  64ad27:	48 8d 4d d0          	lea    rcx,[rbp-0x30]
  64ad2b:	48 83 c1 05          	add    rcx,0x5
  64ad2f:	48 89 ce             	mov    rsi,rcx
  64ad32:	48 89 c7             	mov    rdi,rax
  64ad35:	e8 50 4f fb ff       	call   5ffc8a
  64ad3a:	8b 45 d5             	mov    eax,DWORD PTR [rbp-0x2b]
  64ad3d:	25 ff ff ff 00       	and    eax,0xffffff
  64ad42:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64ad45:	8b 45 d9             	mov    eax,DWORD PTR [rbp-0x27]
  64ad48:	25 ff ff ff 00       	and    eax,0xffffff
  64ad4d:	89 45 d9             	mov    DWORD PTR [rbp-0x27],eax
  64ad50:	44 8b 65 d5          	mov    r12d,DWORD PTR [rbp-0x2b]
  64ad54:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64ad58:	48 05 c0 01 00 00    	add    rax,0x1c0
  64ad5e:	be 02 00 00 00       	mov    esi,0x2
  64ad63:	48 89 c7             	mov    rdi,rax
  64ad66:	e8 cf 9a e8 ff       	call   4d483a
  64ad6b:	6b d8 64             	imul   ebx,eax,0x64
  64ad6e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64ad72:	48 05 c0 01 00 00    	add    rax,0x1c0
  64ad78:	be 01 00 00 00       	mov    esi,0x1
  64ad7d:	48 89 c7             	mov    rdi,rax
  64ad80:	e8 b5 9a e8 ff       	call   4d483a
  64ad85:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  64ad88:	89 da                	mov    edx,ebx
  64ad8a:	89 d0                	mov    eax,edx
  64ad8c:	c1 fa 1f             	sar    edx,0x1f
  64ad8f:	f7 7d bc             	idiv   DWORD PTR [rbp-0x44]
  64ad92:	89 c1                	mov    ecx,eax
  64ad94:	89 c8                	mov    eax,ecx
  64ad96:	c1 e0 18             	shl    eax,0x18
  64ad99:	41 8d 04 04          	lea    eax,[r12+rax*1]
  64ad9d:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64ada0:	8b 5d d9             	mov    ebx,DWORD PTR [rbp-0x27]
  64ada3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64ada7:	48 89 c7             	mov    rdi,rax
  64adaa:	e8 e7 57 fb ff       	call   600596
  64adaf:	c1 e0 18             	shl    eax,0x18
  64adb2:	8d 04 03             	lea    eax,[rbx+rax*1]
  64adb5:	89 45 d9             	mov    DWORD PTR [rbp-0x27],eax
  64adb8:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64adbc:	8b 80 44 13 00 00    	mov    eax,DWORD PTR [rax+0x1344]
  64adc2:	89 45 dd             	mov    DWORD PTR [rbp-0x23],eax
  64adc5:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64adc9:	8b 80 4c 13 00 00    	mov    eax,DWORD PTR [rax+0x134c]
  64adcf:	66 89 45 e1          	mov    WORD PTR [rbp-0x1f],ax
  64add3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64add7:	8b 80 50 13 00 00    	mov    eax,DWORD PTR [rax+0x1350]
  64addd:	88 45 e3             	mov    BYTE PTR [rbp-0x1d],al
  64ade0:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64ade4:	48 05 c0 01 00 00    	add    rax,0x1c0
  64adea:	be c1 00 00 00       	mov    esi,0xc1
  64adef:	48 89 c7             	mov    rdi,rax
  64adf2:	e8 43 9a e8 ff       	call   4d483a
  64adf7:	25 00 04 00 00       	and    eax,0x400
  64adfc:	85 c0                	test   eax,eax
  64adfe:	0f 95 c0             	setne  al
  64ae01:	84 c0                	test   al,al
  64ae03:	74 06                	je     64ae0b
  64ae05:	c6 45 e4 01          	mov    BYTE PTR [rbp-0x1c],0x1
  64ae09:	eb 04                	jmp    64ae0f
  64ae0b:	c6 45 e4 00          	mov    BYTE PTR [rbp-0x1c],0x0
  64ae0f:	48 8b 5d c0          	mov    rbx,QWORD PTR [rbp-0x40]
  64ae13:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  64ae17:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  64ae1b:	41 b8 64 00 00 00    	mov    r8d,0x64
  64ae21:	b9 15 00 00 00       	mov    ecx,0x15
  64ae26:	48 89 de             	mov    rsi,rbx
  64ae29:	48 89 c7             	mov    rdi,rax
  64ae2c:	e8 19 d6 ff ff       	call   64844a
  64ae31:	eb 01                	jmp    64ae34
  64ae33:	90                   	nop
  64ae34:	48 83 c4 40          	add    rsp,0x40
  64ae38:	5b                   	pop    rbx
  64ae39:	41 5c                	pop    r12
  64ae3b:	c9                   	leave
  64ae3c:	c3                   	ret
