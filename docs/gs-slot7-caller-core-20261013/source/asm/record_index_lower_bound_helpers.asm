
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000969eaa <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3bbbf>:
  969eaa:	55                   	push   rbp
  969eab:	48 89 e5             	mov    rbp,rsp
  969eae:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  969eb2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  969eb6:	48 83 c0 08          	add    rax,0x8
  969eba:	c9                   	leave
  969ebb:	c3                   	ret
  969ebc:	55                   	push   rbp
  969ebd:	48 89 e5             	mov    rbp,rsp
  969ec0:	53                   	push   rbx
  969ec1:	48 83 ec 38          	sub    rsp,0x38
  969ec5:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  969ec9:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  969ecd:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  969ed1:	48 89 4d c0          	mov    QWORD PTR [rbp-0x40],rcx
  969ed5:	eb 59                	jmp    969f30 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3bc45>
  969ed7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  969edb:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  969ede:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  969ee2:	48 89 c7             	mov    rdi,rax
  969ee5:	e8 c8 00 00 00       	call   969fb2 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3bcc7>
  969eea:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  969eed:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  969ef1:	48 89 da             	mov    rdx,rbx
  969ef4:	48 89 ce             	mov    rsi,rcx
  969ef7:	48 89 c7             	mov    rdi,rax
  969efa:	e8 1f f3 ff ff       	call   96921e <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3af33>
  969eff:	83 f0 01             	xor    eax,0x1
  969f02:	84 c0                	test   al,al
  969f04:	74 1a                	je     969f20 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3bc35>
  969f06:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  969f0a:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  969f0e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  969f12:	48 89 c7             	mov    rdi,rax
  969f15:	e8 1e 6a b5 ff       	call   4c0938 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x18be>
  969f1a:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  969f1e:	eb 10                	jmp    969f30 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3bc45>
  969f20:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  969f24:	48 89 c7             	mov    rdi,rax
  969f27:	e8 fa 69 b5 ff       	call   4c0926 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x18ac>
  969f2c:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  969f30:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  969f35:	0f 95 c0             	setne  al
  969f38:	84 c0                	test   al,al
  969f3a:	75 9b                	jne    969ed7 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3bbec>
  969f3c:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  969f40:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  969f44:	48 89 d6             	mov    rsi,rdx
  969f47:	48 89 c7             	mov    rdi,rax
  969f4a:	e8 37 00 00 00       	call   969f86 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3bc9b>
  969f4f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  969f53:	48 83 c4 38          	add    rsp,0x38
  969f57:	5b                   	pop    rbx
  969f58:	c9                   	leave
  969f59:	c3                   	ret
  969f5a:	55                   	push   rbp
  969f5b:	48 89 e5             	mov    rbp,rsp
  969f5e:	48 83 ec 20          	sub    rsp,0x20
  969f62:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  969f66:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  969f6a:	48 89 c7             	mov    rdi,rax
  969f6d:	e8 2d 02 00 00       	call   96a19f <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3beb4>
  969f72:	48 89 c2             	mov    rdx,rax
  969f75:	48 8d 45 ff          	lea    rax,[rbp-0x1]
  969f79:	48 89 d6             	mov    rsi,rdx
  969f7c:	48 89 c7             	mov    rdi,rax
  969f7f:	e8 1c 00 00 00       	call   969fa0 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3bcb5>
  969f84:	c9                   	leave
  969f85:	c3                   	ret
  969f86:	55                   	push   rbp
  969f87:	48 89 e5             	mov    rbp,rsp
  969f8a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  969f8e:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  969f92:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  969f96:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  969f9a:	48 89 10             	mov    QWORD PTR [rax],rdx
  969f9d:	c9                   	leave
  969f9e:	c3                   	ret
  969f9f:	90                   	nop
  969fa0:	55                   	push   rbp
  969fa1:	48 89 e5             	mov    rbp,rsp
  969fa4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  969fa8:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  969fac:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  969fb0:	c9                   	leave
  969fb1:	c3                   	ret
  969fb2:	55                   	push   rbp
  969fb3:	48 89 e5             	mov    rbp,rsp
  969fb6:	48 83 ec 20          	sub    rsp,0x20
  969fba:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  969fbe:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  969fc2:	48 89 c7             	mov    rdi,rax
  969fc5:	e8 e7 01 00 00       	call   96a1b1 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3bec6>
  969fca:	48 89 c2             	mov    rdx,rax
  969fcd:	48 8d 45 ff          	lea    rax,[rbp-0x1]
  969fd1:	48 89 d6             	mov    rsi,rdx
  969fd4:	48 89 c7             	mov    rdi,rax
  969fd7:	e8 c4 ff ff ff       	call   969fa0 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3bcb5>
  969fdc:	c9                   	leave
  969fdd:	c3                   	ret
