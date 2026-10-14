
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005d0d24:
  5d0d24:	55                   	push   rbp
  5d0d25:	48 89 e5             	mov    rbp,rsp
  5d0d28:	48 83 ec 20          	sub    rsp,0x20
  5d0d2c:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5d0d30:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d0d34:	48 89 c7             	mov    rdi,rax
  5d0d37:	e8 b2 91 ee ff       	call   4b9eee
  5d0d3c:	85 c0                	test   eax,eax
  5d0d3e:	0f 94 c0             	sete   al
  5d0d41:	84 c0                	test   al,al
  5d0d43:	74 0a                	je     5d0d4f
  5d0d45:	b8 00 00 00 00       	mov    eax,0x0
  5d0d4a:	e9 ab 00 00 00       	jmp    5d0dfa
  5d0d4f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d0d53:	48 89 c7             	mov    rdi,rax
  5d0d56:	e8 85 ee 02 00       	call   5ffbe0
  5d0d5b:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5d0d5f:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  5d0d64:	75 0a                	jne    5d0d70
  5d0d66:	b8 00 00 00 00       	mov    eax,0x0
  5d0d6b:	e9 8a 00 00 00       	jmp    5d0dfa
  5d0d70:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d0d74:	8b 90 84 00 00 00    	mov    edx,DWORD PTR [rax+0x84]
  5d0d7a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d0d7e:	8b 88 80 00 00 00    	mov    ecx,DWORD PTR [rax+0x80]
  5d0d84:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5d0d88:	89 ce                	mov    esi,ecx
  5d0d8a:	48 89 c7             	mov    rdi,rax
  5d0d8d:	e8 38 e9 0f 00       	call   6cf6ca
  5d0d92:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  5d0d95:	81 7d fc 86 ad 8e a1 	cmp    DWORD PTR [rbp-0x4],0xa18ead86
  5d0d9c:	75 07                	jne    5d0da5
  5d0d9e:	b8 01 00 00 00       	mov    eax,0x1
  5d0da3:	eb 55                	jmp    5d0dfa
  5d0da5:	81 7d fc ff 26 d6 6c 	cmp    DWORD PTR [rbp-0x4],0x6cd626ff
  5d0dac:	75 07                	jne    5d0db5
  5d0dae:	b8 02 00 00 00       	mov    eax,0x2
  5d0db3:	eb 45                	jmp    5d0dfa
  5d0db5:	81 7d fc 84 2f ad 6e 	cmp    DWORD PTR [rbp-0x4],0x6ead2f84
  5d0dbc:	75 07                	jne    5d0dc5
  5d0dbe:	b8 03 00 00 00       	mov    eax,0x3
  5d0dc3:	eb 35                	jmp    5d0dfa
  5d0dc5:	81 7d fc 09 d5 64 68 	cmp    DWORD PTR [rbp-0x4],0x6864d509
  5d0dcc:	75 07                	jne    5d0dd5
  5d0dce:	b8 04 00 00 00       	mov    eax,0x4
  5d0dd3:	eb 25                	jmp    5d0dfa
  5d0dd5:	81 7d fc 9e da 33 6a 	cmp    DWORD PTR [rbp-0x4],0x6a33da9e
  5d0ddc:	75 07                	jne    5d0de5
  5d0dde:	b8 05 00 00 00       	mov    eax,0x5
  5d0de3:	eb 15                	jmp    5d0dfa
  5d0de5:	81 7d fc 23 c0 8a 67 	cmp    DWORD PTR [rbp-0x4],0x678ac023
  5d0dec:	75 07                	jne    5d0df5
  5d0dee:	b8 06 00 00 00       	mov    eax,0x6
  5d0df3:	eb 05                	jmp    5d0dfa
  5d0df5:	b8 00 00 00 00       	mov    eax,0x0
  5d0dfa:	c9                   	leave
  5d0dfb:	c3                   	ret
