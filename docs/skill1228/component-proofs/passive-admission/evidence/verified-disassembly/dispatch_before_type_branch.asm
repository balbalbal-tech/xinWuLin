
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006a2d2a <KMissleSet::~KMissleSet()@@Base+0xda38>:
  6a2d2a:	48 83 7d b8 00       	cmpq   $0x0,-0x48(%rbp)
  6a2d2f:	75 0e                	jne    6a2d3f <KMissleSet::~KMissleSet()@@Base+0xda4d>
  6a2d31:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  6a2d35:	48 89 c7             	mov    %rax,%rdi
  6a2d38:	e8 bf b9 f2 ff       	call   5ce6fc <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x9ce2e>
  6a2d3d:	eb 04                	jmp    6a2d43 <KMissleSet::~KMissleSet()@@Base+0xda51>
  6a2d3f:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  6a2d43:	48 89 45 c8          	mov    %rax,-0x38(%rbp)
  6a2d47:	48 83 7d c8 00       	cmpq   $0x0,-0x38(%rbp)
  6a2d4c:	74 5c                	je     6a2daa <KMissleSet::~KMissleSet()@@Base+0xdab8>
  6a2d4e:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  6a2d52:	8b 48 08             	mov    0x8(%rax),%ecx
  6a2d55:	48 8b 55 b0          	mov    -0x50(%rbp),%rdx
  6a2d59:	48 8b 5d c0          	mov    -0x40(%rbp),%rbx
  6a2d5d:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6a2d61:	41 b8 00 00 00 00    	mov    $0x0,%r8d
  6a2d67:	48 89 de             	mov    %rbx,%rsi
  6a2d6a:	48 89 c7             	mov    %rax,%rdi
  6a2d6d:	e8 e4 d6 e3 ff       	call   4e0456 <KNpcTemplate::~KNpcTemplate()@@Base+0x7cac>
  6a2d72:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  6a2d76:	8b 58 08             	mov    0x8(%rax),%ebx
  6a2d79:	48 8b 75 b0          	mov    -0x50(%rbp),%rsi
  6a2d7d:	48 8b 4d c0          	mov    -0x40(%rbp),%rcx
  6a2d81:	8b 55 90             	mov    -0x70(%rbp),%edx
  6a2d84:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6a2d88:	c7 44 24 08 ff ff ff 	movl   $0xffffffff,0x8(%rsp)
  6a2d8f:	ff 
  6a2d90:	c7 04 24 ff ff ff ff 	movl   $0xffffffff,(%rsp)
  6a2d97:	41 b9 00 00 00 00    	mov    $0x0,%r9d
  6a2d9d:	49 89 f0             	mov    %rsi,%r8
  6a2da0:	89 de                	mov    %ebx,%esi
  6a2da2:	48 89 c7             	mov    %rax,%rdi
  6a2da5:	e8 08 d6 e3 ff       	call   4e03b2 <KNpcTemplate::~KNpcTemplate()@@Base+0x7c08>
  6a2daa:	c7 45 d4 00 00 00 00 	movl   $0x0,-0x2c(%rbp)
  6a2db1:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  6a2db5:	8b 40 18             	mov    0x18(%rax),%eax
  6a2db8:	83 f8 32             	cmp    $0x32,%eax
  6a2dbb:	0f 87 69 03 00 00    	ja     6a312a <KMissleSet::~KMissleSet()@@Base+0xde38>
  6a2dc1:	89 c0                	mov    %eax,%eax
  6a2dc3:	48 8d 14 85 00 00 00 	lea    0x0(,%rax,4),%rdx
  6a2dca:	00 
  6a2dcb:	48 8d 05 a6 12 d1 00 	lea    0xd112a6(%rip),%rax        # 13b4078 <KPlayer::ms_nDailyTaskGroup@@Base+0x50b78>
  6a2dd2:	8b 04 02             	mov    (%rdx,%rax,1),%eax
  6a2dd5:	48 63 d0             	movslq %eax,%rdx
  6a2dd8:	48 8d 05 99 12 d1 00 	lea    0xd11299(%rip),%rax        # 13b4078 <KPlayer::ms_nDailyTaskGroup@@Base+0x50b78>
  6a2ddf:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6a2de3:	ff e0                	jmp    *%rax
