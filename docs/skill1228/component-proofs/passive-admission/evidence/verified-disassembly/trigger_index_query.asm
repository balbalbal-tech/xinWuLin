
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000004a2746 <KMutex::~KMutex()@@Base+0x4703a>:
  4a2746:	55                   	push   %rbp
  4a2747:	48 89 e5             	mov    %rsp,%rbp
  4a274a:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  4a274e:	89 75 e4             	mov    %esi,-0x1c(%rbp)
  4a2751:	83 7d e4 00          	cmpl   $0x0,-0x1c(%rbp)
  4a2755:	78 4e                	js     4a27a5 <KMutex::~KMutex()@@Base+0x47099>
  4a2757:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  4a275b:	8b 40 08             	mov    0x8(%rax),%eax
  4a275e:	3b 45 e4             	cmp    -0x1c(%rbp),%eax
  4a2761:	7e 42                	jle    4a27a5 <KMutex::~KMutex()@@Base+0x47099>
  4a2763:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  4a2767:	48 8b 00             	mov    (%rax),%rax
  4a276a:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  4a276d:	48 63 d2             	movslq %edx,%rdx
  4a2770:	48 c1 e2 03          	shl    $0x3,%rdx
  4a2774:	48 01 d0             	add    %rdx,%rax
  4a2777:	8b 40 04             	mov    0x4(%rax),%eax
  4a277a:	89 45 fc             	mov    %eax,-0x4(%rbp)
  4a277d:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  4a2781:	8b 40 0c             	mov    0xc(%rax),%eax
  4a2784:	3b 45 fc             	cmp    -0x4(%rbp),%eax
  4a2787:	7e 1c                	jle    4a27a5 <KMutex::~KMutex()@@Base+0x47099>
  4a2789:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  4a278d:	48 8b 00             	mov    (%rax),%rax
  4a2790:	8b 55 fc             	mov    -0x4(%rbp),%edx
  4a2793:	48 63 d2             	movslq %edx,%rdx
  4a2796:	48 83 c2 01          	add    $0x1,%rdx
  4a279a:	48 c1 e2 03          	shl    $0x3,%rdx
  4a279e:	48 01 d0             	add    %rdx,%rax
  4a27a1:	8b 00                	mov    (%rax),%eax
  4a27a3:	eb 05                	jmp    4a27aa <KMutex::~KMutex()@@Base+0x4709e>
  4a27a5:	b8 00 00 00 00       	mov    $0x0,%eax
  4a27aa:	c9                   	leave
  4a27ab:	c3                   	ret
