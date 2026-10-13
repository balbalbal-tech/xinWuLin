
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000970a00 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42715>:
  970a00:	55                   	push   rbp
  970a01:	48 89 e5             	mov    rbp,rsp
  970a04:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  970a08:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  970a0c:	48 83 c0 08          	add    rax,0x8
  970a10:	c9                   	leave
  970a11:	c3                   	ret
  970a12:	55                   	push   rbp
  970a13:	48 89 e5             	mov    rbp,rsp
  970a16:	48 83 ec 30          	sub    rsp,0x30
  970a1a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  970a1e:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  970a22:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  970a26:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  970a2a:	eb 53                	jmp    970a7f <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42794>
  970a2c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  970a30:	48 89 c7             	mov    rdi,rax
  970a33:	e8 c4 00 00 00       	call   970afc <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42811>
  970a38:	48 89 c1             	mov    rcx,rax
  970a3b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  970a3f:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  970a43:	48 89 ce             	mov    rsi,rcx
  970a46:	48 89 c7             	mov    rdi,rax
  970a49:	e8 5a c9 ae ff       	call   45d3a8 <_ZN6KMutexD1Ev@@Base+0x1c9c>
  970a4e:	83 f0 01             	xor    eax,0x1
  970a51:	84 c0                	test   al,al
  970a53:	74 1a                	je     970a6f <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42784>
  970a55:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  970a59:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  970a5d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  970a61:	48 89 c7             	mov    rdi,rax
  970a64:	e8 01 00 b5 ff       	call   4c0a6a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x19f0>
  970a69:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  970a6d:	eb 10                	jmp    970a7f <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42794>
  970a6f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  970a73:	48 89 c7             	mov    rdi,rax
  970a76:	e8 dd ff b4 ff       	call   4c0a58 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x19de>
  970a7b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  970a7f:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  970a84:	0f 95 c0             	setne  al
  970a87:	84 c0                	test   al,al
  970a89:	75 a1                	jne    970a2c <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42741>
  970a8b:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  970a8f:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  970a93:	48 89 d6             	mov    rsi,rdx
  970a96:	48 89 c7             	mov    rdi,rax
  970a99:	e8 32 00 00 00       	call   970ad0 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x427e5>
  970a9e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  970aa2:	c9                   	leave
  970aa3:	c3                   	ret
  970aa4:	55                   	push   rbp
  970aa5:	48 89 e5             	mov    rbp,rsp
  970aa8:	48 83 ec 20          	sub    rsp,0x20
  970aac:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  970ab0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  970ab4:	48 89 c7             	mov    rdi,rax
  970ab7:	e8 d2 01 00 00       	call   970c8e <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x429a3>
  970abc:	48 89 c2             	mov    rdx,rax
  970abf:	48 8d 45 ff          	lea    rax,[rbp-0x1]
  970ac3:	48 89 d6             	mov    rsi,rdx
  970ac6:	48 89 c7             	mov    rdi,rax
  970ac9:	e8 1c 00 00 00       	call   970aea <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x427ff>
  970ace:	c9                   	leave
  970acf:	c3                   	ret
  970ad0:	55                   	push   rbp
  970ad1:	48 89 e5             	mov    rbp,rsp
  970ad4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  970ad8:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  970adc:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  970ae0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  970ae4:	48 89 10             	mov    QWORD PTR [rax],rdx
  970ae7:	c9                   	leave
  970ae8:	c3                   	ret
  970ae9:	90                   	nop
  970aea:	55                   	push   rbp
  970aeb:	48 89 e5             	mov    rbp,rsp
  970aee:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  970af2:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  970af6:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  970afa:	c9                   	leave
  970afb:	c3                   	ret
  970afc:	55                   	push   rbp
  970afd:	48 89 e5             	mov    rbp,rsp
  970b00:	48 83 ec 20          	sub    rsp,0x20
  970b04:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  970b08:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  970b0c:	48 89 c7             	mov    rdi,rax
  970b0f:	e8 8c 01 00 00       	call   970ca0 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x429b5>
  970b14:	48 89 c2             	mov    rdx,rax
  970b17:	48 8d 45 ff          	lea    rax,[rbp-0x1]
  970b1b:	48 89 d6             	mov    rsi,rdx
  970b1e:	48 89 c7             	mov    rdi,rax
  970b21:	e8 c4 ff ff ff       	call   970aea <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x427ff>
  970b26:	c9                   	leave
  970b27:	c3                   	ret
