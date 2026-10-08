
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

000000000070ef04 <KBuySell::~KBuySell()@@Base+0x12bba>:
  70ef04:	55                   	push   %rbp
  70ef05:	48 89 e5             	mov    %rsp,%rbp
  70ef08:	41 54                	push   %r12
  70ef0a:	53                   	push   %rbx
  70ef0b:	48 81 ec 90 00 00 00 	sub    $0x90,%rsp
  70ef12:	48 89 bd 78 ff ff ff 	mov    %rdi,-0x88(%rbp)
  70ef19:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  70ef20:	48 05 38 28 00 00    	add    $0x2838,%rax
  70ef26:	48 89 c7             	mov    %rax,%rdi
  70ef29:	e8 36 71 02 00       	call   736064 <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x6490>
  70ef2e:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  70ef32:	48 89 c7             	mov    %rax,%rdi
  70ef35:	e8 c4 bb da ff       	call   4baafe <Decrypt@@Base+0xd32f>
  70ef3a:	ba 00 00 00 00       	mov    $0x0,%edx
  70ef3f:	be 00 00 00 00       	mov    $0x0,%esi
  70ef44:	48 8d 3d 5d a3 cc 00 	lea    0xcca35d(%rip),%rdi        # 13d92a8 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x17648>
  70ef4b:	e8 84 b1 84 00       	call   f5a0d4 <KRecycleBin<KPackFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x120>
  70ef50:	48 89 c2             	mov    %rax,%rdx
  70ef53:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  70ef57:	48 89 d6             	mov    %rdx,%rsi
  70ef5a:	48 89 c7             	mov    %rax,%rdi
  70ef5d:	e8 6c bb da ff       	call   4baace <Decrypt@@Base+0xd2ff>
  70ef62:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  70ef66:	48 89 c7             	mov    %rax,%rdi
  70ef69:	e8 c0 bb da ff       	call   4bab2e <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x1a>
  70ef6e:	83 f0 01             	xor    $0x1,%eax
  70ef71:	84 c0                	test   %al,%al
  70ef73:	74 22                	je     70ef97 <KBuySell::~KBuySell()@@Base+0x12c4d>
  70ef75:	48 8d 15 2c a3 cc 00 	lea    0xcca32c(%rip),%rdx        # 13d92a8 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x17648>
  70ef7c:	48 8d 35 4d a3 cc 00 	lea    0xcca34d(%rip),%rsi        # 13d92d0 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x17670>
  70ef83:	bf 03 00 00 00       	mov    $0x3,%edi
  70ef88:	b8 00 00 00 00       	mov    $0x0,%eax
  70ef8d:	e8 0a 13 85 00       	call   f6029c <KLogFile::~KLogFile()@@Base+0x10fc>
  70ef92:	e9 b3 02 00 00       	jmp    70f24a <KBuySell::~KBuySell()@@Base+0x12f00>
  70ef97:	c7 45 e0 02 00 00 00 	movl   $0x2,-0x20(%rbp)
  70ef9e:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  70efa2:	48 89 c7             	mov    %rax,%rdi
  70efa5:	e8 9c bb da ff       	call   4bab46 <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x32>
  70efaa:	48 8b 10             	mov    (%rax),%rdx
  70efad:	48 83 c2 28          	add    $0x28,%rdx
  70efb1:	48 8b 12             	mov    (%rdx),%rdx
  70efb4:	48 89 c7             	mov    %rax,%rdi
  70efb7:	ff d2                	call   *%rdx
  70efb9:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  70efbc:	e9 78 02 00 00       	jmp    70f239 <KBuySell::~KBuySell()@@Base+0x12eef>
  70efc1:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  70efc5:	48 89 c7             	mov    %rax,%rdi
  70efc8:	e8 79 bb da ff       	call   4bab46 <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x32>
  70efcd:	48 8b 10             	mov    (%rax),%rdx
  70efd0:	48 83 c2 30          	add    $0x30,%rdx
  70efd4:	48 8b 1a             	mov    (%rdx),%rbx
  70efd7:	48 8d 55 80          	lea    -0x80(%rbp),%rdx
  70efdb:	8b 75 e0             	mov    -0x20(%rbp),%esi
  70efde:	c7 04 24 01 00 00 00 	movl   $0x1,(%rsp)
  70efe5:	41 b9 40 00 00 00    	mov    $0x40,%r9d
  70efeb:	49 89 d0             	mov    %rdx,%r8
  70efee:	48 8d 0d 04 a3 cc 00 	lea    0xcca304(%rip),%rcx        # 13d92f9 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x17699>
  70eff5:	48 8d 15 fe a2 cc 00 	lea    0xcca2fe(%rip),%rdx        # 13d92fa <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x1769a>
  70effc:	48 89 c7             	mov    %rax,%rdi
  70efff:	ff d3                	call   *%rbx
  70f001:	0f b6 45 80          	movzbl -0x80(%rbp),%eax
  70f005:	84 c0                	test   %al,%al
  70f007:	74 20                	je     70f029 <KBuySell::~KBuySell()@@Base+0x12cdf>
  70f009:	48 8d 55 80          	lea    -0x80(%rbp),%rdx
  70f00d:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  70f014:	48 89 d6             	mov    %rdx,%rsi
  70f017:	48 89 c7             	mov    %rax,%rdi
  70f01a:	e8 b5 02 00 00       	call   70f2d4 <KBuySell::~KBuySell()@@Base+0x12f8a>
  70f01f:	89 45 cc             	mov    %eax,-0x34(%rbp)
  70f022:	8b 45 cc             	mov    -0x34(%rbp),%eax
  70f025:	85 c0                	test   %eax,%eax
  70f027:	75 07                	jne    70f030 <KBuySell::~KBuySell()@@Base+0x12ce6>
  70f029:	b8 01 00 00 00       	mov    $0x1,%eax
  70f02e:	eb 05                	jmp    70f035 <KBuySell::~KBuySell()@@Base+0x12ceb>
  70f030:	b8 00 00 00 00       	mov    $0x0,%eax
  70f035:	84 c0                	test   %al,%al
  70f037:	0f 85 f7 01 00 00    	jne    70f234 <KBuySell::~KBuySell()@@Base+0x12eea>
  70f03d:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  70f044:	48 8d 90 38 28 00 00 	lea    0x2838(%rax),%rdx
  70f04b:	48 8d 45 cc          	lea    -0x34(%rbp),%rax
  70f04f:	48 89 c6             	mov    %rax,%rsi
  70f052:	48 89 d7             	mov    %rdx,%rdi
  70f055:	e8 24 70 02 00       	call   73607e <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x64aa>
  70f05a:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  70f05e:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  70f062:	48 89 c7             	mov    %rax,%rdi
  70f065:	e8 dc ba da ff       	call   4bab46 <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x32>
  70f06a:	48 8b 10             	mov    (%rax),%rdx
  70f06d:	48 83 c2 48          	add    $0x48,%rdx
  70f071:	48 8b 1a             	mov    (%rdx),%rbx
  70f074:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  70f078:	8b 75 e0             	mov    -0x20(%rbp),%esi
  70f07b:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  70f081:	49 89 d0             	mov    %rdx,%r8
  70f084:	b9 00 00 00 00       	mov    $0x0,%ecx
  70f089:	48 8d 15 70 a2 cc 00 	lea    0xcca270(%rip),%rdx        # 13d9300 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x176a0>
  70f090:	48 89 c7             	mov    %rax,%rdi
  70f093:	ff d3                	call   *%rbx
  70f095:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  70f099:	48 89 c7             	mov    %rax,%rdi
  70f09c:	e8 a5 ba da ff       	call   4bab46 <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x32>
  70f0a1:	48 8b 10             	mov    (%rax),%rdx
  70f0a4:	48 83 c2 48          	add    $0x48,%rdx
  70f0a8:	48 8b 1a             	mov    (%rdx),%rbx
  70f0ab:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  70f0af:	48 83 c2 04          	add    $0x4,%rdx
  70f0b3:	8b 75 e0             	mov    -0x20(%rbp),%esi
  70f0b6:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  70f0bc:	49 89 d0             	mov    %rdx,%r8
  70f0bf:	b9 00 00 00 00       	mov    $0x0,%ecx
  70f0c4:	48 8d 15 52 a2 cc 00 	lea    0xcca252(%rip),%rdx        # 13d931d <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x176bd>
  70f0cb:	48 89 c7             	mov    %rax,%rdi
  70f0ce:	ff d3                	call   *%rbx
  70f0d0:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  70f0d4:	48 89 c7             	mov    %rax,%rdi
  70f0d7:	e8 6a ba da ff       	call   4bab46 <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x32>
  70f0dc:	48 8b 10             	mov    (%rax),%rdx
  70f0df:	48 83 c2 48          	add    $0x48,%rdx
  70f0e3:	48 8b 1a             	mov    (%rdx),%rbx
  70f0e6:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  70f0ea:	48 83 c2 08          	add    $0x8,%rdx
  70f0ee:	8b 75 e0             	mov    -0x20(%rbp),%esi
  70f0f1:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  70f0f7:	49 89 d0             	mov    %rdx,%r8
  70f0fa:	b9 00 00 00 00       	mov    $0x0,%ecx
  70f0ff:	48 8d 15 35 a2 cc 00 	lea    0xcca235(%rip),%rdx        # 13d933b <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x176db>
  70f106:	48 89 c7             	mov    %rax,%rdi
  70f109:	ff d3                	call   *%rbx
  70f10b:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  70f10f:	48 89 c7             	mov    %rax,%rdi
  70f112:	e8 2f ba da ff       	call   4bab46 <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x32>
  70f117:	48 8b 10             	mov    (%rax),%rdx
  70f11a:	48 83 c2 48          	add    $0x48,%rdx
  70f11e:	48 8b 1a             	mov    (%rdx),%rbx
  70f121:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  70f125:	48 83 c2 0c          	add    $0xc,%rdx
  70f129:	8b 75 e0             	mov    -0x20(%rbp),%esi
  70f12c:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  70f132:	49 89 d0             	mov    %rdx,%r8
  70f135:	b9 00 00 00 00       	mov    $0x0,%ecx
  70f13a:	48 8d 15 12 a2 cc 00 	lea    0xcca212(%rip),%rdx        # 13d9353 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x176f3>
  70f141:	48 89 c7             	mov    %rax,%rdi
  70f144:	ff d3                	call   *%rbx
  70f146:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  70f14a:	48 89 c7             	mov    %rax,%rdi
  70f14d:	e8 f4 b9 da ff       	call   4bab46 <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x32>
  70f152:	48 8b 10             	mov    (%rax),%rdx
  70f155:	48 83 c2 48          	add    $0x48,%rdx
  70f159:	48 8b 1a             	mov    (%rdx),%rbx
  70f15c:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  70f160:	48 83 c2 10          	add    $0x10,%rdx
  70f164:	8b 75 e0             	mov    -0x20(%rbp),%esi
  70f167:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  70f16d:	49 89 d0             	mov    %rdx,%r8
  70f170:	b9 00 00 00 00       	mov    $0x0,%ecx
  70f175:	48 8d 15 f0 a1 cc 00 	lea    0xcca1f0(%rip),%rdx        # 13d936c <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x1770c>
  70f17c:	48 89 c7             	mov    %rax,%rdi
  70f17f:	ff d3                	call   *%rbx
  70f181:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  70f185:	48 89 c7             	mov    %rax,%rdi
  70f188:	e8 b9 b9 da ff       	call   4bab46 <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x32>
  70f18d:	48 8b 10             	mov    (%rax),%rdx
  70f190:	48 83 c2 48          	add    $0x48,%rdx
  70f194:	48 8b 1a             	mov    (%rdx),%rbx
  70f197:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  70f19b:	48 83 c2 14          	add    $0x14,%rdx
  70f19f:	8b 75 e0             	mov    -0x20(%rbp),%esi
  70f1a2:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  70f1a8:	49 89 d0             	mov    %rdx,%r8
  70f1ab:	b9 00 00 00 00       	mov    $0x0,%ecx
  70f1b0:	48 8d 15 cc a1 cc 00 	lea    0xcca1cc(%rip),%rdx        # 13d9383 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x17723>
  70f1b7:	48 89 c7             	mov    %rax,%rdi
  70f1ba:	ff d3                	call   *%rbx
  70f1bc:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  70f1c0:	48 89 c7             	mov    %rax,%rdi
  70f1c3:	e8 7e b9 da ff       	call   4bab46 <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x32>
  70f1c8:	48 8b 10             	mov    (%rax),%rdx
  70f1cb:	48 83 c2 48          	add    $0x48,%rdx
  70f1cf:	48 8b 1a             	mov    (%rdx),%rbx
  70f1d2:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  70f1d6:	48 83 c2 20          	add    $0x20,%rdx
  70f1da:	8b 75 e0             	mov    -0x20(%rbp),%esi
  70f1dd:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  70f1e3:	49 89 d0             	mov    %rdx,%r8
  70f1e6:	b9 00 00 00 00       	mov    $0x0,%ecx
  70f1eb:	48 8d 15 a9 a1 cc 00 	lea    0xcca1a9(%rip),%rdx        # 13d939b <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x1773b>
  70f1f2:	48 89 c7             	mov    %rax,%rdi
  70f1f5:	ff d3                	call   *%rbx
  70f1f7:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  70f1fb:	48 89 c7             	mov    %rax,%rdi
  70f1fe:	e8 43 b9 da ff       	call   4bab46 <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x32>
  70f203:	48 8b 10             	mov    (%rax),%rdx
  70f206:	48 83 c2 48          	add    $0x48,%rdx
  70f20a:	48 8b 1a             	mov    (%rdx),%rbx
  70f20d:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  70f211:	48 83 c2 24          	add    $0x24,%rdx
  70f215:	8b 75 e0             	mov    -0x20(%rbp),%esi
  70f218:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  70f21e:	49 89 d0             	mov    %rdx,%r8
  70f221:	b9 00 00 00 00       	mov    $0x0,%ecx
  70f226:	48 8d 15 83 a1 cc 00 	lea    0xcca183(%rip),%rdx        # 13d93b0 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x17750>
  70f22d:	48 89 c7             	mov    %rax,%rdi
  70f230:	ff d3                	call   *%rbx
  70f232:	eb 01                	jmp    70f235 <KBuySell::~KBuySell()@@Base+0x12eeb>
  70f234:	90                   	nop
  70f235:	83 45 e0 01          	addl   $0x1,-0x20(%rbp)
  70f239:	8b 45 e0             	mov    -0x20(%rbp),%eax
  70f23c:	3b 45 e4             	cmp    -0x1c(%rbp),%eax
  70f23f:	0f 9e c0             	setle  %al
  70f242:	84 c0                	test   %al,%al
  70f244:	0f 85 77 fd ff ff    	jne    70efc1 <KBuySell::~KBuySell()@@Base+0x12c77>
  70f24a:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  70f251:	48 89 c7             	mov    %rax,%rdi
  70f254:	e8 af e1 01 00       	call   72d408 <KSpecialAttribute::AttackPercentAdd(int, KNpc*, int)@@Base+0xc2>
  70f259:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  70f260:	48 05 98 28 00 00    	add    $0x2898,%rax
  70f266:	48 89 c7             	mov    %rax,%rdi
  70f269:	e8 4c 09 41 00       	call   b1fbba <KNpcEvent2Magic::KMagicValueSetFactory::KMagicValueSetPool<KNpcEvent2Magic::KMagicValue>::~KMagicValueSetPool()@@Base+0x129a>
  70f26e:	eb 1f                	jmp    70f28f <KBuySell::~KBuySell()@@Base+0x12f45>
  70f270:	89 d3                	mov    %edx,%ebx
  70f272:	49 89 c4             	mov    %rax,%r12
  70f275:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  70f279:	48 89 c7             	mov    %rax,%rdi
  70f27c:	e8 93 b8 da ff       	call   4bab14 <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base>
  70f281:	4c 89 e0             	mov    %r12,%rax
  70f284:	48 63 d3             	movslq %ebx,%rdx
  70f287:	48 89 c7             	mov    %rax,%rdi
  70f28a:	e8 99 c5 d3 ff       	call   44b828 <_Unwind_Resume@plt>
  70f28f:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  70f293:	48 89 c7             	mov    %rax,%rdi
  70f296:	e8 79 b8 da ff       	call   4bab14 <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base>
  70f29b:	48 81 c4 90 00 00 00 	add    $0x90,%rsp
  70f2a2:	5b                   	pop    %rbx
  70f2a3:	41 5c                	pop    %r12
  70f2a5:	c9                   	leave
  70f2a6:	c3                   	ret
