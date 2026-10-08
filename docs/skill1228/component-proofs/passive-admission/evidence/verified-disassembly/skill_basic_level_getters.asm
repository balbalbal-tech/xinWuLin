
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006b13e4 <KSkill::SprintEffectCallback(int, int, bool, int, int, int)@@Base+0x7602>:
  6b13e4:	55                   	push   %rbp
  6b13e5:	48 89 e5             	mov    %rsp,%rbp
  6b13e8:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  6b13ec:	89 75 f4             	mov    %esi,-0xc(%rbp)
  6b13ef:	8b 55 f4             	mov    -0xc(%rbp),%edx
  6b13f2:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  6b13f6:	48 63 d2             	movslq %edx,%rdx
  6b13f9:	8b 44 90 08          	mov    0x8(%rax,%rdx,4),%eax
  6b13fd:	c9                   	leave
  6b13fe:	c3                   	ret
  6b13ff:	90                   	nop
  6b1400:	55                   	push   %rbp
  6b1401:	48 89 e5             	mov    %rsp,%rbp
  6b1404:	53                   	push   %rbx
  6b1405:	48 89 7d f0          	mov    %rdi,-0x10(%rbp)
  6b1409:	89 75 ec             	mov    %esi,-0x14(%rbp)
  6b140c:	89 55 e8             	mov    %edx,-0x18(%rbp)
  6b140f:	8b 45 e8             	mov    -0x18(%rbp),%eax
  6b1412:	8b 55 ec             	mov    -0x14(%rbp),%edx
  6b1415:	48 8b 4d f0          	mov    -0x10(%rbp),%rcx
  6b1419:	48 63 da             	movslq %edx,%rbx
  6b141c:	48 63 d0             	movslq %eax,%rdx
  6b141f:	48 89 d0             	mov    %rdx,%rax
  6b1422:	48 c1 e0 02          	shl    $0x2,%rax
  6b1426:	48 01 d0             	add    %rdx,%rax
  6b1429:	48 01 c0             	add    %rax,%rax
  6b142c:	48 01 d0             	add    %rdx,%rax
  6b142f:	48 c1 e0 03          	shl    $0x3,%rax
  6b1433:	48 01 d8             	add    %rbx,%rax
  6b1436:	48 83 c0 24          	add    $0x24,%rax
  6b143a:	8b 44 81 08          	mov    0x8(%rcx,%rax,4),%eax
  6b143e:	5b                   	pop    %rbx
  6b143f:	c9                   	leave
  6b1440:	c3                   	ret
