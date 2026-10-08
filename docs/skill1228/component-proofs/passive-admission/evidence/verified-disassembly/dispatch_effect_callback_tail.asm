
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006a312a <KMissleSet::~KMissleSet()@@Base+0xde38>:
  6a312a:	83 7d d4 00          	cmpl   $0x0,-0x2c(%rbp)
  6a312e:	0f 84 f4 00 00 00    	je     6a3228 <KMissleSet::~KMissleSet()@@Base+0xdf36>
  6a3134:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  6a3138:	8b 50 08             	mov    0x8(%rax),%edx
  6a313b:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  6a313f:	8b 4d 90             	mov    -0x70(%rbp),%ecx
  6a3142:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  6a3148:	f3 0f 10 05 a8 d0 d1 	movss  0xd1d0a8(%rip),%xmm0        # 13c01f8 <KPlayer::ms_nDailyTaskGroup@@Base+0x5ccf8>
  6a314f:	00 
  6a3150:	41 b8 ff ff ff ff    	mov    $0xffffffff,%r8d
  6a3156:	48 89 c6             	mov    %rax,%rsi
  6a3159:	48 8b 05 c0 a7 7e 01 	mov    0x17ea7c0(%rip),%rax        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  6a3160:	48 89 c7             	mov    %rax,%rdi
  6a3163:	e8 e2 e0 01 00       	call   6c124a <KSkillManager::~KSkillManager()@@Base+0x2f4e>
  6a3168:	48 83 7d c0 00       	cmpq   $0x0,-0x40(%rbp)
  6a316d:	74 52                	je     6a31c1 <KMissleSet::~KMissleSet()@@Base+0xdecf>
  6a316f:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  6a3173:	8b 40 18             	mov    0x18(%rax),%eax
  6a3176:	89 45 e8             	mov    %eax,-0x18(%rbp)
  6a3179:	83 7d e8 ff          	cmpl   $0xffffffff,-0x18(%rbp)
  6a317d:	74 42                	je     6a31c1 <KMissleSet::~KMissleSet()@@Base+0xdecf>
  6a317f:	83 7d e8 00          	cmpl   $0x0,-0x18(%rbp)
  6a3183:	74 3c                	je     6a31c1 <KMissleSet::~KMissleSet()@@Base+0xdecf>
  6a3185:	83 7d e8 03          	cmpl   $0x3,-0x18(%rbp)
  6a3189:	74 36                	je     6a31c1 <KMissleSet::~KMissleSet()@@Base+0xdecf>
  6a318b:	83 7d e8 19          	cmpl   $0x19,-0x18(%rbp)
  6a318f:	74 30                	je     6a31c1 <KMissleSet::~KMissleSet()@@Base+0xdecf>
  6a3191:	83 7d e8 06          	cmpl   $0x6,-0x18(%rbp)
  6a3195:	74 2a                	je     6a31c1 <KMissleSet::~KMissleSet()@@Base+0xdecf>
  6a3197:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  6a319b:	48 8d 98 30 0c 00 00 	lea    0xc30(%rax),%rbx
  6a31a2:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  6a31a6:	41 b8 00 00 00 00    	mov    $0x0,%r8d
  6a31ac:	b9 00 00 00 00       	mov    $0x0,%ecx
  6a31b1:	48 89 c2             	mov    %rax,%rdx
  6a31b4:	be 06 00 00 00       	mov    $0x6,%esi
  6a31b9:	48 89 df             	mov    %rbx,%rdi
  6a31bc:	e8 a3 4c 47 00       	call   b17e64 <KEventObserveable::~KEventObserveable()@@Base+0x7fd0>
  6a31c1:	48 83 7d b8 00       	cmpq   $0x0,-0x48(%rbp)
  6a31c6:	0f 84 87 00 00 00    	je     6a3253 <KMissleSet::~KMissleSet()@@Base+0xdf61>
  6a31cc:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  6a31d0:	48 8b 00             	mov    (%rax),%rax
  6a31d3:	48 83 c0 10          	add    $0x10,%rax
  6a31d7:	48 8b 00             	mov    (%rax),%rax
  6a31da:	48 8b 55 98          	mov    -0x68(%rbp),%rdx
  6a31de:	be 06 00 00 00       	mov    $0x6,%esi
  6a31e3:	48 89 d7             	mov    %rdx,%rdi
  6a31e6:	ff d0                	call   *%rax
  6a31e8:	89 45 ec             	mov    %eax,-0x14(%rbp)
  6a31eb:	83 7d ec 00          	cmpl   $0x0,-0x14(%rbp)
  6a31ef:	78 62                	js     6a3253 <KMissleSet::~KMissleSet()@@Base+0xdf61>
  6a31f1:	83 7d ec 07          	cmpl   $0x7,-0x14(%rbp)
  6a31f5:	7f 5c                	jg     6a3253 <KMissleSet::~KMissleSet()@@Base+0xdf61>
  6a31f7:	c6 45 a0 04          	movb   $0x4,-0x60(%rbp)
  6a31fb:	c7 45 a1 ff ff ff ff 	movl   $0xffffffff,-0x5f(%rbp)
  6a3202:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  6a3206:	48 8d 98 f8 50 00 00 	lea    0x50f8(%rax),%rbx
  6a320d:	48 8d 45 a0          	lea    -0x60(%rbp),%rax
  6a3211:	b9 04 00 00 00       	mov    $0x4,%ecx
  6a3216:	ba 44 01 00 00       	mov    $0x144,%edx
  6a321b:	48 89 c6             	mov    %rax,%rsi
  6a321e:	48 89 df             	mov    %rbx,%rdi
  6a3221:	e8 c6 ed 31 00       	call   9c1fec <KAffairData::~KAffairData()@@Base+0x78ae>
  6a3226:	eb 2b                	jmp    6a3253 <KMissleSet::~KMissleSet()@@Base+0xdf61>
  6a3228:	48 83 7d b8 00       	cmpq   $0x0,-0x48(%rbp)
  6a322d:	74 24                	je     6a3253 <KMissleSet::~KMissleSet()@@Base+0xdf61>
  6a322f:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  6a3233:	8b 48 08             	mov    0x8(%rax),%ecx
  6a3236:	48 8b 55 b0          	mov    -0x50(%rbp),%rdx
  6a323a:	48 8b 5d c0          	mov    -0x40(%rbp),%rbx
  6a323e:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  6a3242:	41 b8 00 00 00 00    	mov    $0x0,%r8d
  6a3248:	48 89 de             	mov    %rbx,%rsi
  6a324b:	48 89 c7             	mov    %rax,%rdi
  6a324e:	e8 03 d2 e3 ff       	call   4e0456 <KNpcTemplate::~KNpcTemplate()@@Base+0x7cac>
  6a3253:	8b 45 d4             	mov    -0x2c(%rbp),%eax
  6a3256:	48 83 ec 80          	sub    $0xffffffffffffff80,%rsp
  6a325a:	5b                   	pop    %rbx
  6a325b:	41 5c                	pop    %r12
  6a325d:	c9                   	leave
  6a325e:	c3                   	ret
