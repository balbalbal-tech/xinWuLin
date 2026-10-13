
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000969a72 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b787>:
  969a72:	55                   	push   rbp
  969a73:	48 89 e5             	mov    rbp,rsp
  969a76:	41 54                	push   r12
  969a78:	53                   	push   rbx
  969a79:	48 83 ec 30          	sub    rsp,0x30
  969a7d:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  969a81:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  969a85:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  969a89:	48 89 c7             	mov    rdi,rax
  969a8c:	e8 19 04 00 00       	call   969eaa <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3bbbf>
  969a91:	49 89 c4             	mov    r12,rax
  969a94:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  969a98:	48 89 c7             	mov    rdi,rax
  969a9b:	e8 c8 66 b5 ff       	call   4c0168 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x10ee>
  969aa0:	48 89 c3             	mov    rbx,rax
  969aa3:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  969aa7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  969aab:	48 89 d1             	mov    rcx,rdx
  969aae:	4c 89 e2             	mov    rdx,r12
  969ab1:	48 89 de             	mov    rsi,rbx
  969ab4:	48 89 c7             	mov    rdi,rax
  969ab7:	e8 00 04 00 00       	call   969ebc <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3bbd1>
  969abc:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  969ac0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  969ac4:	48 89 c7             	mov    rdi,rax
  969ac7:	e8 60 00 00 00       	call   969b2c <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b841>
  969acc:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  969ad0:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  969ad4:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  969ad8:	48 89 d6             	mov    rsi,rdx
  969adb:	48 89 c7             	mov    rdi,rax
  969ade:	e8 5b f9 ff ff       	call   96943e <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b153>
  969ae3:	84 c0                	test   al,al
  969ae5:	75 29                	jne    969b10 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b825>
  969ae7:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  969aeb:	48 89 c7             	mov    rdi,rax
  969aee:	e8 67 04 00 00       	call   969f5a <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3bc6f>
  969af3:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  969af6:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  969afa:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  969afd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  969b01:	48 89 ce             	mov    rsi,rcx
  969b04:	48 89 c7             	mov    rdi,rax
  969b07:	e8 12 f7 ff ff       	call   96921e <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3af33>
  969b0c:	84 c0                	test   al,al
  969b0e:	74 0e                	je     969b1e <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b833>
  969b10:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  969b14:	48 89 c7             	mov    rdi,rax
  969b17:	e8 10 00 00 00       	call   969b2c <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b841>
  969b1c:	eb 04                	jmp    969b22 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b837>
  969b1e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  969b22:	48 83 c4 30          	add    rsp,0x30
  969b26:	5b                   	pop    rbx
  969b27:	41 5c                	pop    r12
  969b29:	c9                   	leave
  969b2a:	c3                   	ret
  969b2b:	90                   	nop
  969b2c:	55                   	push   rbp
  969b2d:	48 89 e5             	mov    rbp,rsp
  969b30:	48 83 ec 20          	sub    rsp,0x20
  969b34:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  969b38:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  969b3c:	48 83 c0 08          	add    rax,0x8
  969b40:	48 89 c2             	mov    rdx,rax
  969b43:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  969b47:	48 89 d6             	mov    rsi,rdx
  969b4a:	48 89 c7             	mov    rdi,rax
  969b4d:	e8 34 04 00 00       	call   969f86 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3bc9b>
  969b52:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  969b56:	c9                   	leave
  969b57:	c3                   	ret
