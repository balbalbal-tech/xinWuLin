
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005ffb94:
  5ffb94:	55                   	push   rbp
  5ffb95:	48 89 e5             	mov    rbp,rsp
  5ffb98:	48 83 ec 10          	sub    rsp,0x10
  5ffb9c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5ffba0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffba4:	48 89 c7             	mov    rdi,rax
  5ffba7:	e8 42 a3 eb ff       	call   4b9eee
  5ffbac:	85 c0                	test   eax,eax
  5ffbae:	0f 95 c0             	setne  al
  5ffbb1:	84 c0                	test   al,al
  5ffbb3:	74 24                	je     5ffbd9
  5ffbb5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffbb9:	8b 90 3c 01 00 00    	mov    edx,DWORD PTR [rax+0x13c]
  5ffbbf:	48 8b 05 02 e9 88 01 	mov    rax,QWORD PTR [rip+0x188e902]        # 1e8e4c8
  5ffbc6:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5ffbcd:	89 d6                	mov    esi,edx
  5ffbcf:	48 89 c7             	mov    rdi,rax
  5ffbd2:	e8 65 53 ed ff       	call   4d4f3c
  5ffbd7:	eb 05                	jmp    5ffbde
  5ffbd9:	b8 00 00 00 00       	mov    eax,0x0
  5ffbde:	c9                   	leave
  5ffbdf:	c3                   	ret
  5ffbe0:	55                   	push   rbp
  5ffbe1:	48 89 e5             	mov    rbp,rsp
  5ffbe4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5ffbe8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffbec:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ffbef:	85 c0                	test   eax,eax
  5ffbf1:	78 0b                	js     5ffbfe
  5ffbf3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffbf7:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5ffbfa:	85 c0                	test   eax,eax
  5ffbfc:	79 07                	jns    5ffc05
  5ffbfe:	b8 00 00 00 00       	mov    eax,0x0
  5ffc03:	eb 36                	jmp    5ffc3b
  5ffc05:	48 8b 05 5c e3 88 01 	mov    rax,QWORD PTR [rip+0x188e35c]        # 1e8df68
  5ffc0c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5ffc0f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffc13:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ffc16:	48 98                	cdqe
  5ffc18:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5ffc1f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5ffc23:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  5ffc27:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffc2b:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5ffc2e:	48 98                	cdqe
  5ffc30:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  5ffc37:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5ffc3b:	c9                   	leave
  5ffc3c:	c3                   	ret
