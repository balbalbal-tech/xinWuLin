
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

000000000076997c <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x39da8>:
  76997c:	55                   	push   %rbp
  76997d:	48 89 e5             	mov    %rsp,%rbp
  769980:	48 83 ec 20          	sub    $0x20,%rsp
  769984:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  769988:	89 75 e4             	mov    %esi,-0x1c(%rbp)
  76998b:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  76998f:	48 8d 48 68          	lea    0x68(%rax),%rcx
  769993:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  769996:	89 c2                	mov    %eax,%edx
  769998:	be 00 00 00 00       	mov    $0x0,%esi
  76999d:	48 89 cf             	mov    %rcx,%rdi
  7699a0:	e8 75 a6 fd ff       	call   74401a <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x14446>
  7699a5:	89 45 fc             	mov    %eax,-0x4(%rbp)
  7699a8:	83 7d fc 00          	cmpl   $0x0,-0x4(%rbp)
  7699ac:	7e 50                	jle    7699fe <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x39e2a>
  7699ae:	8b 45 fc             	mov    -0x4(%rbp),%eax
  7699b1:	48 8b 4d e8          	mov    -0x18(%rbp),%rcx
  7699b5:	48 63 d0             	movslq %eax,%rdx
  7699b8:	48 89 d0             	mov    %rdx,%rax
  7699bb:	48 c1 e0 02          	shl    $0x2,%rax
  7699bf:	48 01 d0             	add    %rdx,%rax
  7699c2:	48 c1 e0 02          	shl    $0x2,%rax
  7699c6:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  7699ca:	48 05 a0 02 00 00    	add    $0x2a0,%rax
  7699d0:	8b 40 08             	mov    0x8(%rax),%eax
  7699d3:	85 c0                	test   %eax,%eax
  7699d5:	7e 27                	jle    7699fe <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x39e2a>
  7699d7:	8b 45 fc             	mov    -0x4(%rbp),%eax
  7699da:	48 8b 4d e8          	mov    -0x18(%rbp),%rcx
  7699de:	48 63 d0             	movslq %eax,%rdx
  7699e1:	48 89 d0             	mov    %rdx,%rax
  7699e4:	48 c1 e0 02          	shl    $0x2,%rax
  7699e8:	48 01 d0             	add    %rdx,%rax
  7699eb:	48 c1 e0 02          	shl    $0x2,%rax
  7699ef:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  7699f3:	48 05 a0 02 00 00    	add    $0x2a0,%rax
  7699f9:	8b 40 08             	mov    0x8(%rax),%eax
  7699fc:	eb 05                	jmp    769a03 <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x39e2f>
  7699fe:	b8 00 00 00 00       	mov    $0x0,%eax
  769a03:	c9                   	leave
  769a04:	c3                   	ret
