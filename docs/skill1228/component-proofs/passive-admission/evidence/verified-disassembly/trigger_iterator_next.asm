
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000870848 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x3760e>:
  870848:	55                   	push   %rbp
  870849:	48 89 e5             	mov    %rsp,%rbp
  87084c:	48 83 ec 20          	sub    $0x20,%rsp
  870850:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  870854:	48 89 75 f0          	mov    %rsi,-0x10(%rbp)
  870858:	89 55 ec             	mov    %edx,-0x14(%rbp)
  87085b:	48 83 7d f0 00       	cmpq   $0x0,-0x10(%rbp)
  870860:	74 0b                	je     87086d <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x37633>
  870862:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  870866:	48 c7 00 00 00 00 00 	movq   $0x0,(%rax)
  87086d:	83 7d ec 00          	cmpl   $0x0,-0x14(%rbp)
  870871:	78 0d                	js     870880 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x37646>
  870873:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  870877:	8b 55 ec             	mov    -0x14(%rbp),%edx
  87087a:	89 90 b0 05 00 00    	mov    %edx,0x5b0(%rax)
  870880:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  870884:	8b 90 b0 05 00 00    	mov    0x5b0(%rax),%edx
  87088a:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  87088e:	89 d6                	mov    %edx,%esi
  870890:	48 89 c7             	mov    %rax,%rdi
  870893:	e8 ae 1e c3 ff       	call   4a2746 <KMutex::~KMutex()@@Base+0x4703a>
  870898:	48 8b 55 f8          	mov    -0x8(%rbp),%rdx
  87089c:	89 82 b0 05 00 00    	mov    %eax,0x5b0(%rdx)
  8708a2:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  8708a6:	8b 80 b0 05 00 00    	mov    0x5b0(%rax),%eax
  8708ac:	85 c0                	test   %eax,%eax
  8708ae:	7e 35                	jle    8708e5 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x376ab>
  8708b0:	48 83 7d f0 00       	cmpq   $0x0,-0x10(%rbp)
  8708b5:	74 2e                	je     8708e5 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x376ab>
  8708b7:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  8708bb:	48 8d 48 10          	lea    0x10(%rax),%rcx
  8708bf:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  8708c3:	8b 80 b0 05 00 00    	mov    0x5b0(%rax),%eax
  8708c9:	48 63 d0             	movslq %eax,%rdx
  8708cc:	48 89 d0             	mov    %rdx,%rax
  8708cf:	48 c1 e0 03          	shl    $0x3,%rax
  8708d3:	48 01 d0             	add    %rdx,%rax
  8708d6:	48 c1 e0 02          	shl    $0x2,%rax
  8708da:	48 8d 14 01          	lea    (%rcx,%rax,1),%rdx
  8708de:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  8708e2:	48 89 10             	mov    %rdx,(%rax)
  8708e5:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  8708e9:	8b 80 b0 05 00 00    	mov    0x5b0(%rax),%eax
  8708ef:	c9                   	leave
  8708f0:	c3                   	ret
