
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000cc2040 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x22152>:
  cc2040:	55                   	push   %rbp
  cc2041:	48 89 e5             	mov    %rsp,%rbp
  cc2044:	48 83 ec 60          	sub    $0x60,%rsp
  cc2048:	48 89 7d b8          	mov    %rdi,-0x48(%rbp)
  cc204c:	89 75 b4             	mov    %esi,-0x4c(%rbp)
  cc204f:	89 55 b0             	mov    %edx,-0x50(%rbp)
  cc2052:	89 4d ac             	mov    %ecx,-0x54(%rbp)
  cc2055:	83 7d b0 00          	cmpl   $0x0,-0x50(%rbp)
  cc2059:	78 06                	js     cc2061 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x22173>
  cc205b:	83 7d b0 02          	cmpl   $0x2,-0x50(%rbp)
  cc205f:	7e 0a                	jle    cc206b <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x2217d>
  cc2061:	b8 00 00 00 00       	mov    $0x0,%eax
  cc2066:	e9 e0 00 00 00       	jmp    cc214b <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x2225d>
  cc206b:	8b 45 b0             	mov    -0x50(%rbp),%eax
  cc206e:	48 63 d0             	movslq %eax,%rdx
  cc2071:	48 89 d0             	mov    %rdx,%rax
  cc2074:	48 01 c0             	add    %rax,%rax
  cc2077:	48 01 d0             	add    %rdx,%rax
  cc207a:	48 83 c0 01          	add    $0x1,%rax
  cc207e:	48 c1 e0 04          	shl    $0x4,%rax
  cc2082:	48 03 45 b8          	add    -0x48(%rbp),%rax
  cc2086:	48 8d 55 b4          	lea    -0x4c(%rbp),%rdx
  cc208a:	48 89 d6             	mov    %rdx,%rsi
  cc208d:	48 89 c7             	mov    %rax,%rdi
  cc2090:	e8 5b 69 00 00       	call   cc89f0 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x28b02>
  cc2095:	48 89 45 d0          	mov    %rax,-0x30(%rbp)
  cc2099:	8b 45 b0             	mov    -0x50(%rbp),%eax
  cc209c:	48 63 d0             	movslq %eax,%rdx
  cc209f:	48 89 d0             	mov    %rdx,%rax
  cc20a2:	48 01 c0             	add    %rax,%rax
  cc20a5:	48 01 d0             	add    %rdx,%rax
  cc20a8:	48 83 c0 01          	add    $0x1,%rax
  cc20ac:	48 c1 e0 04          	shl    $0x4,%rax
  cc20b0:	48 03 45 b8          	add    -0x48(%rbp),%rax
  cc20b4:	48 89 c7             	mov    %rax,%rdi
  cc20b7:	e8 5a 69 00 00       	call   cc8a16 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x28b28>
  cc20bc:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  cc20c0:	48 8d 55 e0          	lea    -0x20(%rbp),%rdx
  cc20c4:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  cc20c8:	48 89 d6             	mov    %rdx,%rsi
  cc20cb:	48 89 c7             	mov    %rax,%rdi
  cc20ce:	e8 5d 69 00 00       	call   cc8a30 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x28b42>
  cc20d3:	84 c0                	test   %al,%al
  cc20d5:	74 07                	je     cc20de <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x221f0>
  cc20d7:	b8 00 00 00 00       	mov    $0x0,%eax
  cc20dc:	eb 6d                	jmp    cc214b <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x2225d>
  cc20de:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  cc20e2:	48 89 c7             	mov    %rax,%rdi
  cc20e5:	e8 68 69 00 00       	call   cc8a52 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x28b64>
  cc20ea:	48 8d 50 08          	lea    0x8(%rax),%rdx
  cc20ee:	48 8d 45 ac          	lea    -0x54(%rbp),%rax
  cc20f2:	48 89 c6             	mov    %rax,%rsi
  cc20f5:	48 89 d7             	mov    %rdx,%rdi
  cc20f8:	e8 6b 69 00 00       	call   cc8a68 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x28b7a>
  cc20fd:	48 89 45 c0          	mov    %rax,-0x40(%rbp)
  cc2101:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  cc2105:	48 89 c7             	mov    %rax,%rdi
  cc2108:	e8 45 69 00 00       	call   cc8a52 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x28b64>
  cc210d:	48 83 c0 08          	add    $0x8,%rax
  cc2111:	48 89 c7             	mov    %rax,%rdi
  cc2114:	e8 75 69 00 00       	call   cc8a8e <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x28ba0>
  cc2119:	48 89 45 f0          	mov    %rax,-0x10(%rbp)
  cc211d:	48 8d 55 f0          	lea    -0x10(%rbp),%rdx
  cc2121:	48 8d 45 c0          	lea    -0x40(%rbp),%rax
  cc2125:	48 89 d6             	mov    %rdx,%rsi
  cc2128:	48 89 c7             	mov    %rax,%rdi
  cc212b:	e8 78 69 00 00       	call   cc8aa8 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x28bba>
  cc2130:	84 c0                	test   %al,%al
  cc2132:	74 07                	je     cc213b <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x2224d>
  cc2134:	b8 00 00 00 00       	mov    $0x0,%eax
  cc2139:	eb 10                	jmp    cc214b <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x2225d>
  cc213b:	48 8d 45 c0          	lea    -0x40(%rbp),%rax
  cc213f:	48 89 c7             	mov    %rax,%rdi
  cc2142:	e8 83 69 00 00       	call   cc8aca <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x28bdc>
  cc2147:	48 83 c0 04          	add    $0x4,%rax
  cc214b:	c9                   	leave
  cc214c:	c3                   	ret
  cc214d:	90                   	nop
