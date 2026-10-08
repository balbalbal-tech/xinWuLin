
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006bf210 <KSkillManager::~KSkillManager()@@Base+0xf14>:
  6bf210:	48 8b 85 88 fe ff ff 	mov    -0x178(%rbp),%rax
  6bf217:	48 8b 80 f0 00 00 00 	mov    0xf0(%rax),%rax
  6bf21e:	48 8b 00             	mov    (%rax),%rax
  6bf221:	48 83 c0 48          	add    $0x48,%rax
  6bf225:	48 8b 00             	mov    (%rax),%rax
  6bf228:	48 8b 55 c0          	mov    -0x40(%rbp),%rdx
  6bf22c:	48 8d 4a 2c          	lea    0x2c(%rdx),%rcx
  6bf230:	48 8b 95 88 fe ff ff 	mov    -0x178(%rbp),%rdx
  6bf237:	48 8b 9a f0 00 00 00 	mov    0xf0(%rdx),%rbx
  6bf23e:	8b 75 bc             	mov    -0x44(%rbp),%esi
  6bf241:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  6bf247:	49 89 c8             	mov    %rcx,%r8
  6bf24a:	b9 14 00 00 00       	mov    $0x14,%ecx
  6bf24f:	48 8d 15 a3 2b d0 00 	lea    0xd02ba3(%rip),%rdx        # 13c1df9 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x199>
  6bf256:	48 89 df             	mov    %rbx,%rdi
  6bf259:	ff d0                	call   *%rax
  6bf25b:	48 8b 85 88 fe ff ff 	mov    -0x178(%rbp),%rax
  6bf262:	48 8b 80 f0 00 00 00 	mov    0xf0(%rax),%rax
  6bf269:	48 8b 00             	mov    (%rax),%rax
  6bf26c:	48 83 c0 48          	add    $0x48,%rax
  6bf270:	48 8b 00             	mov    (%rax),%rax
  6bf273:	48 8b 55 c0          	mov    -0x40(%rbp),%rdx
  6bf277:	48 8d 7a 30          	lea    0x30(%rdx),%rdi
  6bf27b:	48 8b 55 c0          	mov    -0x40(%rbp),%rdx
  6bf27f:	8b 52 2c             	mov    0x2c(%rdx),%edx
  6bf282:	48 8b 8d 88 fe ff ff 	mov    -0x178(%rbp),%rcx
  6bf289:	48 8b 99 f0 00 00 00 	mov    0xf0(%rcx),%rbx
  6bf290:	8b 75 bc             	mov    -0x44(%rbp),%esi
  6bf293:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  6bf299:	49 89 f8             	mov    %rdi,%r8
  6bf29c:	89 d1                	mov    %edx,%ecx
  6bf29e:	48 8d 15 5d 2b d0 00 	lea    0xd02b5d(%rip),%rdx        # 13c1e02 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x1a2>
  6bf2a5:	48 89 df             	mov    %rbx,%rdi
  6bf2a8:	ff d0                	call   *%rax
  6bf2aa:	48 8b 85 88 fe ff ff 	mov    -0x178(%rbp),%rax
  6bf2b1:	48 8b 80 f0 00 00 00 	mov    0xf0(%rax),%rax
  6bf2b8:	48 8b 00             	mov    (%rax),%rax
  6bf2bb:	48 83 c0 48          	add    $0x48,%rax
  6bf2bf:	48 8b 00             	mov    (%rax),%rax
  6bf2c2:	48 8b 55 c0          	mov    -0x40(%rbp),%rdx
  6bf2c6:	48 8d 7a 34          	lea    0x34(%rdx),%rdi
  6bf2ca:	48 8b 55 c0          	mov    -0x40(%rbp),%rdx
  6bf2ce:	8b 52 2c             	mov    0x2c(%rdx),%edx
  6bf2d1:	48 8b 8d 88 fe ff ff 	mov    -0x178(%rbp),%rcx
  6bf2d8:	48 8b 99 f0 00 00 00 	mov    0xf0(%rcx),%rbx
  6bf2df:	8b 75 bc             	mov    -0x44(%rbp),%esi
  6bf2e2:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  6bf2e8:	49 89 f8             	mov    %rdi,%r8
  6bf2eb:	89 d1                	mov    %edx,%ecx
  6bf2ed:	48 8d 15 1d 2b d0 00 	lea    0xd02b1d(%rip),%rdx        # 13c1e11 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x1b1>
  6bf2f4:	48 89 df             	mov    %rbx,%rdi
  6bf2f7:	ff d0                	call   *%rax
  6bf2f9:	c7 45 cc 00 00 00 00 	movl   $0x0,-0x34(%rbp)
  6bf300:	e9 80 00 00 00       	jmp    6bf385 <KSkillManager::~KSkillManager()@@Base+0x1089>
  6bf305:	8b 45 cc             	mov    -0x34(%rbp),%eax
  6bf308:	8d 50 01             	lea    0x1(%rax),%edx
  6bf30b:	48 8d 85 90 fe ff ff 	lea    -0x170(%rbp),%rax
  6bf312:	48 8d 35 0d 2b d0 00 	lea    0xd02b0d(%rip),%rsi        # 13c1e26 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x1c6>
  6bf319:	48 89 c7             	mov    %rax,%rdi
  6bf31c:	b8 00 00 00 00       	mov    $0x0,%eax
  6bf321:	e8 92 cc d8 ff       	call   44bfb8 <sprintf@plt>
  6bf326:	48 8b 85 88 fe ff ff 	mov    -0x178(%rbp),%rax
  6bf32d:	48 8b 80 f0 00 00 00 	mov    0xf0(%rax),%rax
  6bf334:	48 8b 00             	mov    (%rax),%rax
  6bf337:	48 83 c0 48          	add    $0x48,%rax
  6bf33b:	48 8b 00             	mov    (%rax),%rax
  6bf33e:	8b 55 cc             	mov    -0x34(%rbp),%edx
  6bf341:	48 63 d2             	movslq %edx,%rdx
  6bf344:	48 83 c2 0c          	add    $0xc,%rdx
  6bf348:	48 c1 e2 02          	shl    $0x2,%rdx
  6bf34c:	48 03 55 c0          	add    -0x40(%rbp),%rdx
  6bf350:	48 8d 7a 08          	lea    0x8(%rdx),%rdi
  6bf354:	48 8b 55 c0          	mov    -0x40(%rbp),%rdx
  6bf358:	8b 4a 34             	mov    0x34(%rdx),%ecx
  6bf35b:	48 8b 95 88 fe ff ff 	mov    -0x178(%rbp),%rdx
  6bf362:	48 8b 9a f0 00 00 00 	mov    0xf0(%rdx),%rbx
  6bf369:	48 8d 95 90 fe ff ff 	lea    -0x170(%rbp),%rdx
  6bf370:	8b 75 bc             	mov    -0x44(%rbp),%esi
  6bf373:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  6bf379:	49 89 f8             	mov    %rdi,%r8
  6bf37c:	48 89 df             	mov    %rbx,%rdi
  6bf37f:	ff d0                	call   *%rax
  6bf381:	83 45 cc 01          	addl   $0x1,-0x34(%rbp)
  6bf385:	83 7d cc 04          	cmpl   $0x4,-0x34(%rbp)
  6bf389:	0f 9e c0             	setle  %al
  6bf38c:	84 c0                	test   %al,%al
  6bf38e:	0f 85 71 ff ff ff    	jne    6bf305 <KSkillManager::~KSkillManager()@@Base+0x1009>
