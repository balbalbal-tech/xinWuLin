
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000cc214e <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x22260>:
  cc214e:	55                   	push   %rbp
  cc214f:	48 89 e5             	mov    %rsp,%rbp
  cc2152:	53                   	push   %rbx
  cc2153:	48 83 ec 38          	sub    $0x38,%rsp
  cc2157:	48 89 7d d8          	mov    %rdi,-0x28(%rbp)
  cc215b:	89 75 d4             	mov    %esi,-0x2c(%rbp)
  cc215e:	89 55 d0             	mov    %edx,-0x30(%rbp)
  cc2161:	89 4d cc             	mov    %ecx,-0x34(%rbp)
  cc2164:	44 89 45 c8          	mov    %r8d,-0x38(%rbp)
  cc2168:	8b 4d cc             	mov    -0x34(%rbp),%ecx
  cc216b:	8b 55 d0             	mov    -0x30(%rbp),%edx
  cc216e:	8b 5d d4             	mov    -0x2c(%rbp),%ebx
  cc2171:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  cc2175:	89 de                	mov    %ebx,%esi
  cc2177:	48 89 c7             	mov    %rax,%rdi
  cc217a:	e8 c1 fe ff ff       	call   cc2040 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x22152>
  cc217f:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  cc2183:	8b 45 c8             	mov    -0x38(%rbp),%eax
  cc2186:	89 45 ec             	mov    %eax,-0x14(%rbp)
  cc2189:	48 83 7d e0 00       	cmpq   $0x0,-0x20(%rbp)
  cc218e:	74 34                	je     cc21c4 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x222d6>
  cc2190:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  cc2194:	8b 58 04             	mov    0x4(%rax),%ebx
  cc2197:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  cc219b:	8b 40 08             	mov    0x8(%rax),%eax
  cc219e:	83 c0 64             	add    $0x64,%eax
  cc21a1:	89 c1                	mov    %eax,%ecx
  cc21a3:	0f af 4d c8          	imul   -0x38(%rbp),%ecx
  cc21a7:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  cc21ac:	89 c8                	mov    %ecx,%eax
  cc21ae:	f7 ea                	imul   %edx
  cc21b0:	c1 fa 05             	sar    $0x5,%edx
  cc21b3:	89 c8                	mov    %ecx,%eax
  cc21b5:	c1 f8 1f             	sar    $0x1f,%eax
  cc21b8:	89 d1                	mov    %edx,%ecx
  cc21ba:	29 c1                	sub    %eax,%ecx
  cc21bc:	89 c8                	mov    %ecx,%eax
  cc21be:	8d 04 03             	lea    (%rbx,%rax,1),%eax
  cc21c1:	89 45 c8             	mov    %eax,-0x38(%rbp)
  cc21c4:	8b 45 c8             	mov    -0x38(%rbp),%eax
  cc21c7:	48 83 c4 38          	add    $0x38,%rsp
  cc21cb:	5b                   	pop    %rbx
  cc21cc:	c9                   	leave
  cc21cd:	c3                   	ret
