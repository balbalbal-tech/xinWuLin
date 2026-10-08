
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006a7b5c <KMissleSet::~KMissleSet()@@Base+0x1286a>:
  6a7b5c:	55                   	push   %rbp
  6a7b5d:	48 89 e5             	mov    %rsp,%rbp
  6a7b60:	53                   	push   %rbx
  6a7b61:	48 83 ec 48          	sub    $0x48,%rsp
  6a7b65:	48 89 7d d8          	mov    %rdi,-0x28(%rbp)
  6a7b69:	89 75 d4             	mov    %esi,-0x2c(%rbp)
  6a7b6c:	89 55 d0             	mov    %edx,-0x30(%rbp)
  6a7b6f:	48 8b 05 52 69 7e 01 	mov    0x17e6952(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6a7b76:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  6a7b7d:	8b 55 d4             	mov    -0x2c(%rbp),%edx
  6a7b80:	89 d6                	mov    %edx,%esi
  6a7b82:	48 89 c7             	mov    %rax,%rdi
  6a7b85:	e8 a4 38 e1 ff       	call   4bb42e <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x91a>
  6a7b8a:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  6a7b8e:	48 83 7d e8 00       	cmpq   $0x0,-0x18(%rbp)
  6a7b93:	75 07                	jne    6a7b9c <KMissleSet::~KMissleSet()@@Base+0x128aa>
  6a7b95:	b8 00 00 00 00       	mov    $0x0,%eax
  6a7b9a:	eb 4b                	jmp    6a7be7 <KMissleSet::~KMissleSet()@@Base+0x128f5>
  6a7b9c:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  6a7ba0:	8b 50 08             	mov    0x8(%rax),%edx
  6a7ba3:	8b 4d d0             	mov    -0x30(%rbp),%ecx
  6a7ba6:	8b 5d d4             	mov    -0x2c(%rbp),%ebx
  6a7ba9:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6a7bad:	c7 44 24 18 00 00 00 	movl   $0x0,0x18(%rsp)
  6a7bb4:	00 
  6a7bb5:	c7 44 24 10 00 00 00 	movl   $0x0,0x10(%rsp)
  6a7bbc:	00 
  6a7bbd:	c7 44 24 08 00 00 00 	movl   $0x0,0x8(%rsp)
  6a7bc4:	00 
  6a7bc5:	c7 04 24 00 00 00 00 	movl   $0x0,(%rsp)
  6a7bcc:	41 b9 00 00 00 00    	mov    $0x0,%r9d
  6a7bd2:	41 b8 01 00 00 00    	mov    $0x1,%r8d
  6a7bd8:	89 de                	mov    %ebx,%esi
  6a7bda:	48 89 c7             	mov    %rax,%rdi
  6a7bdd:	e8 a2 c8 f0 ff       	call   5b4484 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82bb6>
  6a7be2:	b8 01 00 00 00       	mov    $0x1,%eax
  6a7be7:	48 83 c4 48          	add    $0x48,%rsp
  6a7beb:	5b                   	pop    %rbx
  6a7bec:	c9                   	leave
  6a7bed:	c3                   	ret
