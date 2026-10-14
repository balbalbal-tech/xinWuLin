
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006d048c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6182>:
  6d048c:	55                   	push   rbp
  6d048d:	48 89 e5             	mov    rbp,rsp
  6d0490:	53                   	push   rbx
  6d0491:	48 89 7d e0          	mov    QWORD PTR [rbp-0x20],rdi
  6d0495:	89 75 dc             	mov    DWORD PTR [rbp-0x24],esi
  6d0498:	89 55 d8             	mov    DWORD PTR [rbp-0x28],edx
  6d049b:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  6d049e:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  6d04a5:	00 
  6d04a6:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6d04aa:	78 12                	js     6d04be <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x61b4>
  6d04ac:	83 7d dc 0f          	cmp    DWORD PTR [rbp-0x24],0xf
  6d04b0:	7f 0c                	jg     6d04be <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x61b4>
  6d04b2:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6d04b6:	78 06                	js     6d04be <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x61b4>
  6d04b8:	83 7d d8 1f          	cmp    DWORD PTR [rbp-0x28],0x1f
  6d04bc:	7e 0a                	jle    6d04c8 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x61be>
  6d04be:	b8 00 00 00 00       	mov    eax,0x0
  6d04c3:	e9 8d 09 00 00       	jmp    6d0e55 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6b4b>
  6d04c8:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6d04cb:	83 f8 01             	cmp    eax,0x1
  6d04ce:	74 34                	je     6d0504 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x61fa>
  6d04d0:	83 f8 01             	cmp    eax,0x1
  6d04d3:	7f 09                	jg     6d04de <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x61d4>
  6d04d5:	85 c0                	test   eax,eax
  6d04d7:	74 18                	je     6d04f1 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x61e7>
  6d04d9:	e9 17 09 00 00       	jmp    6d0df5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6aeb>
  6d04de:	83 f8 02             	cmp    eax,0x2
  6d04e1:	74 34                	je     6d0517 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x620d>
  6d04e3:	83 f8 03             	cmp    eax,0x3
  6d04e6:	0f 84 44 06 00 00    	je     6d0b30 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6826>
  6d04ec:	e9 04 09 00 00       	jmp    6d0df5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6aeb>
  6d04f1:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d04f5:	48 05 70 11 00 00    	add    rax,0x1170
  6d04fb:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6d04ff:	e9 f1 08 00 00       	jmp    6d0df5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6aeb>
  6d0504:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d0508:	48 05 70 13 00 00    	add    rax,0x1370
  6d050e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6d0512:	e9 de 08 00 00       	jmp    6d0df5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6aeb>
  6d0517:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6d051a:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d051d:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6d0521:	48 98                	cdqe
  6d0523:	48 63 c9             	movsxd rcx,ecx
  6d0526:	48 c1 e1 04          	shl    rcx,0x4
  6d052a:	48 01 ca             	add    rdx,rcx
  6d052d:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d0531:	48 05 70 11 00 00    	add    rax,0x1170
  6d0537:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d053a:	84 c0                	test   al,al
  6d053c:	74 4f                	je     6d058d <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6283>
  6d053e:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0541:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d0544:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d0548:	48 63 ca             	movsxd rcx,edx
  6d054b:	48 63 f0             	movsxd rsi,eax
  6d054e:	48 c1 e6 04          	shl    rsi,0x4
  6d0552:	48 01 f3             	add    rbx,rsi
  6d0555:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6d0559:	48 81 c1 70 11 00 00 	add    rcx,0x1170
  6d0560:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6d0563:	83 e9 01             	sub    ecx,0x1
  6d0566:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d056a:	48 63 d2             	movsxd rdx,edx
  6d056d:	48 98                	cdqe
  6d056f:	48 c1 e0 04          	shl    rax,0x4
  6d0573:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6d0577:	48 01 d0             	add    rax,rdx
  6d057a:	48 05 70 11 00 00    	add    rax,0x1170
  6d0580:	88 08                	mov    BYTE PTR [rax],cl
  6d0582:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6d0586:	79 0f                	jns    6d0597 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x628d>
  6d0588:	e9 9b 00 00 00       	jmp    6d0628 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x631e>
  6d058d:	b8 00 00 00 00       	mov    eax,0x0
  6d0592:	e9 be 08 00 00       	jmp    6d0e55 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6b4b>
  6d0597:	83 7d dc 0f          	cmp    DWORD PTR [rbp-0x24],0xf
  6d059b:	0f 8f 87 00 00 00    	jg     6d0628 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x631e>
  6d05a1:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d05a4:	83 c0 01             	add    eax,0x1
  6d05a7:	85 c0                	test   eax,eax
  6d05a9:	78 7d                	js     6d0628 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x631e>
  6d05ab:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d05ae:	83 c0 01             	add    eax,0x1
  6d05b1:	83 f8 1f             	cmp    eax,0x1f
  6d05b4:	7f 72                	jg     6d0628 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x631e>
  6d05b6:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d05b9:	8d 48 01             	lea    ecx,[rax+0x1]
  6d05bc:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d05bf:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6d05c3:	48 98                	cdqe
  6d05c5:	48 63 c9             	movsxd rcx,ecx
  6d05c8:	48 c1 e1 04          	shl    rcx,0x4
  6d05cc:	48 01 ca             	add    rdx,rcx
  6d05cf:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d05d3:	48 05 70 15 00 00    	add    rax,0x1570
  6d05d9:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d05dc:	84 c0                	test   al,al
  6d05de:	74 48                	je     6d0628 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x631e>
  6d05e0:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d05e3:	8d 50 01             	lea    edx,[rax+0x1]
  6d05e6:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d05e9:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d05ed:	48 63 c8             	movsxd rcx,eax
  6d05f0:	48 63 f2             	movsxd rsi,edx
  6d05f3:	48 c1 e6 04          	shl    rsi,0x4
  6d05f7:	48 01 f3             	add    rbx,rsi
  6d05fa:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6d05fe:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6d0605:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6d0608:	83 e9 01             	sub    ecx,0x1
  6d060b:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d060f:	48 98                	cdqe
  6d0611:	48 63 d2             	movsxd rdx,edx
  6d0614:	48 c1 e2 04          	shl    rdx,0x4
  6d0618:	48 8d 14 13          	lea    rdx,[rbx+rdx*1]
  6d061c:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d0620:	48 05 70 15 00 00    	add    rax,0x1570
  6d0626:	88 08                	mov    BYTE PTR [rax],cl
  6d0628:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6d062c:	0f 88 91 00 00 00    	js     6d06c3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x63b9>
  6d0632:	83 7d dc 0f          	cmp    DWORD PTR [rbp-0x24],0xf
  6d0636:	0f 8f 87 00 00 00    	jg     6d06c3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x63b9>
  6d063c:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d063f:	83 e8 01             	sub    eax,0x1
  6d0642:	85 c0                	test   eax,eax
  6d0644:	78 7d                	js     6d06c3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x63b9>
  6d0646:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0649:	83 e8 01             	sub    eax,0x1
  6d064c:	83 f8 1f             	cmp    eax,0x1f
  6d064f:	7f 72                	jg     6d06c3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x63b9>
  6d0651:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0654:	8d 48 ff             	lea    ecx,[rax-0x1]
  6d0657:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d065a:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6d065e:	48 98                	cdqe
  6d0660:	48 63 c9             	movsxd rcx,ecx
  6d0663:	48 c1 e1 04          	shl    rcx,0x4
  6d0667:	48 01 ca             	add    rdx,rcx
  6d066a:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d066e:	48 05 70 15 00 00    	add    rax,0x1570
  6d0674:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d0677:	84 c0                	test   al,al
  6d0679:	74 48                	je     6d06c3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x63b9>
  6d067b:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d067e:	8d 50 ff             	lea    edx,[rax-0x1]
  6d0681:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0684:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d0688:	48 63 c8             	movsxd rcx,eax
  6d068b:	48 63 f2             	movsxd rsi,edx
  6d068e:	48 c1 e6 04          	shl    rsi,0x4
  6d0692:	48 01 f3             	add    rbx,rsi
  6d0695:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6d0699:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6d06a0:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6d06a3:	83 e9 01             	sub    ecx,0x1
  6d06a6:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d06aa:	48 98                	cdqe
  6d06ac:	48 63 d2             	movsxd rdx,edx
  6d06af:	48 c1 e2 04          	shl    rdx,0x4
  6d06b3:	48 8d 14 13          	lea    rdx,[rbx+rdx*1]
  6d06b7:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d06bb:	48 05 70 15 00 00    	add    rax,0x1570
  6d06c1:	88 08                	mov    BYTE PTR [rax],cl
  6d06c3:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6d06c7:	78 7d                	js     6d0746 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x643c>
  6d06c9:	83 7d dc 0f          	cmp    DWORD PTR [rbp-0x24],0xf
  6d06cd:	7f 77                	jg     6d0746 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x643c>
  6d06cf:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6d06d3:	78 71                	js     6d0746 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x643c>
  6d06d5:	83 7d d8 1f          	cmp    DWORD PTR [rbp-0x28],0x1f
  6d06d9:	7f 6b                	jg     6d0746 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x643c>
  6d06db:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6d06de:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d06e1:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6d06e5:	48 98                	cdqe
  6d06e7:	48 63 c9             	movsxd rcx,ecx
  6d06ea:	48 c1 e1 04          	shl    rcx,0x4
  6d06ee:	48 01 ca             	add    rdx,rcx
  6d06f1:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d06f5:	48 05 70 15 00 00    	add    rax,0x1570
  6d06fb:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d06fe:	84 c0                	test   al,al
  6d0700:	74 44                	je     6d0746 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x643c>
  6d0702:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0705:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d0708:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d070c:	48 63 ca             	movsxd rcx,edx
  6d070f:	48 63 f0             	movsxd rsi,eax
  6d0712:	48 c1 e6 04          	shl    rsi,0x4
  6d0716:	48 01 f3             	add    rbx,rsi
  6d0719:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6d071d:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6d0724:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6d0727:	83 e9 01             	sub    ecx,0x1
  6d072a:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d072e:	48 63 d2             	movsxd rdx,edx
  6d0731:	48 98                	cdqe
  6d0733:	48 c1 e0 04          	shl    rax,0x4
  6d0737:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6d073b:	48 01 d0             	add    rax,rdx
  6d073e:	48 05 70 15 00 00    	add    rax,0x1570
  6d0744:	88 08                	mov    BYTE PTR [rax],cl
  6d0746:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0749:	83 c0 01             	add    eax,0x1
  6d074c:	85 c0                	test   eax,eax
  6d074e:	0f 88 9f 00 00 00    	js     6d07f3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x64e9>
  6d0754:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0757:	83 c0 01             	add    eax,0x1
  6d075a:	83 f8 0f             	cmp    eax,0xf
  6d075d:	0f 8f 90 00 00 00    	jg     6d07f3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x64e9>
  6d0763:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0766:	83 c0 01             	add    eax,0x1
  6d0769:	85 c0                	test   eax,eax
  6d076b:	0f 88 82 00 00 00    	js     6d07f3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x64e9>
  6d0771:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0774:	83 c0 01             	add    eax,0x1
  6d0777:	83 f8 1f             	cmp    eax,0x1f
  6d077a:	7f 77                	jg     6d07f3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x64e9>
  6d077c:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d077f:	8d 48 01             	lea    ecx,[rax+0x1]
  6d0782:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0785:	83 c0 01             	add    eax,0x1
  6d0788:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6d078c:	48 98                	cdqe
  6d078e:	48 63 c9             	movsxd rcx,ecx
  6d0791:	48 c1 e1 04          	shl    rcx,0x4
  6d0795:	48 01 ca             	add    rdx,rcx
  6d0798:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d079c:	48 05 70 15 00 00    	add    rax,0x1570
  6d07a2:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d07a5:	84 c0                	test   al,al
  6d07a7:	74 4a                	je     6d07f3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x64e9>
  6d07a9:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d07ac:	83 c0 01             	add    eax,0x1
  6d07af:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d07b2:	83 c2 01             	add    edx,0x1
  6d07b5:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d07b9:	48 63 ca             	movsxd rcx,edx
  6d07bc:	48 63 f0             	movsxd rsi,eax
  6d07bf:	48 c1 e6 04          	shl    rsi,0x4
  6d07c3:	48 01 f3             	add    rbx,rsi
  6d07c6:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6d07ca:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6d07d1:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6d07d4:	83 e9 01             	sub    ecx,0x1
  6d07d7:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d07db:	48 63 d2             	movsxd rdx,edx
  6d07de:	48 98                	cdqe
  6d07e0:	48 c1 e0 04          	shl    rax,0x4
  6d07e4:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6d07e8:	48 01 d0             	add    rax,rdx
  6d07eb:	48 05 70 15 00 00    	add    rax,0x1570
  6d07f1:	88 08                	mov    BYTE PTR [rax],cl
  6d07f3:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d07f6:	83 c0 01             	add    eax,0x1
  6d07f9:	85 c0                	test   eax,eax
  6d07fb:	0f 88 9f 00 00 00    	js     6d08a0 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6596>
  6d0801:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0804:	83 c0 01             	add    eax,0x1
  6d0807:	83 f8 0f             	cmp    eax,0xf
  6d080a:	0f 8f 90 00 00 00    	jg     6d08a0 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6596>
  6d0810:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0813:	83 e8 01             	sub    eax,0x1
  6d0816:	85 c0                	test   eax,eax
  6d0818:	0f 88 82 00 00 00    	js     6d08a0 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6596>
  6d081e:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0821:	83 e8 01             	sub    eax,0x1
  6d0824:	83 f8 1f             	cmp    eax,0x1f
  6d0827:	7f 77                	jg     6d08a0 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6596>
  6d0829:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d082c:	8d 48 ff             	lea    ecx,[rax-0x1]
  6d082f:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0832:	83 c0 01             	add    eax,0x1
  6d0835:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6d0839:	48 98                	cdqe
  6d083b:	48 63 c9             	movsxd rcx,ecx
  6d083e:	48 c1 e1 04          	shl    rcx,0x4
  6d0842:	48 01 ca             	add    rdx,rcx
  6d0845:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d0849:	48 05 70 15 00 00    	add    rax,0x1570
  6d084f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d0852:	84 c0                	test   al,al
  6d0854:	74 4a                	je     6d08a0 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6596>
  6d0856:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0859:	83 e8 01             	sub    eax,0x1
  6d085c:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d085f:	83 c2 01             	add    edx,0x1
  6d0862:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d0866:	48 63 ca             	movsxd rcx,edx
  6d0869:	48 63 f0             	movsxd rsi,eax
  6d086c:	48 c1 e6 04          	shl    rsi,0x4
  6d0870:	48 01 f3             	add    rbx,rsi
  6d0873:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6d0877:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6d087e:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6d0881:	83 e9 01             	sub    ecx,0x1
  6d0884:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d0888:	48 63 d2             	movsxd rdx,edx
  6d088b:	48 98                	cdqe
  6d088d:	48 c1 e0 04          	shl    rax,0x4
  6d0891:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6d0895:	48 01 d0             	add    rax,rdx
  6d0898:	48 05 70 15 00 00    	add    rax,0x1570
  6d089e:	88 08                	mov    BYTE PTR [rax],cl
  6d08a0:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d08a3:	83 c0 01             	add    eax,0x1
  6d08a6:	85 c0                	test   eax,eax
  6d08a8:	0f 88 88 00 00 00    	js     6d0936 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x662c>
  6d08ae:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d08b1:	83 c0 01             	add    eax,0x1
  6d08b4:	83 f8 0f             	cmp    eax,0xf
  6d08b7:	7f 7d                	jg     6d0936 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x662c>
  6d08b9:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6d08bd:	78 77                	js     6d0936 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x662c>
  6d08bf:	83 7d d8 1f          	cmp    DWORD PTR [rbp-0x28],0x1f
  6d08c3:	7f 71                	jg     6d0936 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x662c>
  6d08c5:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6d08c8:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d08cb:	83 c0 01             	add    eax,0x1
  6d08ce:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6d08d2:	48 98                	cdqe
  6d08d4:	48 63 c9             	movsxd rcx,ecx
  6d08d7:	48 c1 e1 04          	shl    rcx,0x4
  6d08db:	48 01 ca             	add    rdx,rcx
  6d08de:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d08e2:	48 05 70 15 00 00    	add    rax,0x1570
  6d08e8:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d08eb:	84 c0                	test   al,al
  6d08ed:	74 47                	je     6d0936 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x662c>
  6d08ef:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d08f2:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d08f5:	83 c2 01             	add    edx,0x1
  6d08f8:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d08fc:	48 63 ca             	movsxd rcx,edx
  6d08ff:	48 63 f0             	movsxd rsi,eax
  6d0902:	48 c1 e6 04          	shl    rsi,0x4
  6d0906:	48 01 f3             	add    rbx,rsi
  6d0909:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6d090d:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6d0914:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6d0917:	83 e9 01             	sub    ecx,0x1
  6d091a:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d091e:	48 63 d2             	movsxd rdx,edx
  6d0921:	48 98                	cdqe
  6d0923:	48 c1 e0 04          	shl    rax,0x4
  6d0927:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6d092b:	48 01 d0             	add    rax,rdx
  6d092e:	48 05 70 15 00 00    	add    rax,0x1570
  6d0934:	88 08                	mov    BYTE PTR [rax],cl
  6d0936:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0939:	83 e8 01             	sub    eax,0x1
  6d093c:	85 c0                	test   eax,eax
  6d093e:	0f 88 9f 00 00 00    	js     6d09e3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x66d9>
  6d0944:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0947:	83 e8 01             	sub    eax,0x1
  6d094a:	83 f8 0f             	cmp    eax,0xf
  6d094d:	0f 8f 90 00 00 00    	jg     6d09e3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x66d9>
  6d0953:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0956:	83 c0 01             	add    eax,0x1
  6d0959:	85 c0                	test   eax,eax
  6d095b:	0f 88 82 00 00 00    	js     6d09e3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x66d9>
  6d0961:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0964:	83 c0 01             	add    eax,0x1
  6d0967:	83 f8 1f             	cmp    eax,0x1f
  6d096a:	7f 77                	jg     6d09e3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x66d9>
  6d096c:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d096f:	8d 48 01             	lea    ecx,[rax+0x1]
  6d0972:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0975:	83 e8 01             	sub    eax,0x1
  6d0978:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6d097c:	48 98                	cdqe
  6d097e:	48 63 c9             	movsxd rcx,ecx
  6d0981:	48 c1 e1 04          	shl    rcx,0x4
  6d0985:	48 01 ca             	add    rdx,rcx
  6d0988:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d098c:	48 05 70 15 00 00    	add    rax,0x1570
  6d0992:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d0995:	84 c0                	test   al,al
  6d0997:	74 4a                	je     6d09e3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x66d9>
  6d0999:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d099c:	83 c0 01             	add    eax,0x1
  6d099f:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d09a2:	83 ea 01             	sub    edx,0x1
  6d09a5:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d09a9:	48 63 ca             	movsxd rcx,edx
  6d09ac:	48 63 f0             	movsxd rsi,eax
  6d09af:	48 c1 e6 04          	shl    rsi,0x4
  6d09b3:	48 01 f3             	add    rbx,rsi
  6d09b6:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6d09ba:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6d09c1:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6d09c4:	83 e9 01             	sub    ecx,0x1
  6d09c7:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d09cb:	48 63 d2             	movsxd rdx,edx
  6d09ce:	48 98                	cdqe
  6d09d0:	48 c1 e0 04          	shl    rax,0x4
  6d09d4:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6d09d8:	48 01 d0             	add    rax,rdx
  6d09db:	48 05 70 15 00 00    	add    rax,0x1570
  6d09e1:	88 08                	mov    BYTE PTR [rax],cl
  6d09e3:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d09e6:	83 e8 01             	sub    eax,0x1
  6d09e9:	85 c0                	test   eax,eax
  6d09eb:	0f 88 9f 00 00 00    	js     6d0a90 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6786>
  6d09f1:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d09f4:	83 e8 01             	sub    eax,0x1
  6d09f7:	83 f8 0f             	cmp    eax,0xf
  6d09fa:	0f 8f 90 00 00 00    	jg     6d0a90 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6786>
  6d0a00:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0a03:	83 e8 01             	sub    eax,0x1
  6d0a06:	85 c0                	test   eax,eax
  6d0a08:	0f 88 82 00 00 00    	js     6d0a90 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6786>
  6d0a0e:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0a11:	83 e8 01             	sub    eax,0x1
  6d0a14:	83 f8 1f             	cmp    eax,0x1f
  6d0a17:	7f 77                	jg     6d0a90 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6786>
  6d0a19:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0a1c:	8d 48 ff             	lea    ecx,[rax-0x1]
  6d0a1f:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0a22:	83 e8 01             	sub    eax,0x1
  6d0a25:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6d0a29:	48 98                	cdqe
  6d0a2b:	48 63 c9             	movsxd rcx,ecx
  6d0a2e:	48 c1 e1 04          	shl    rcx,0x4
  6d0a32:	48 01 ca             	add    rdx,rcx
  6d0a35:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d0a39:	48 05 70 15 00 00    	add    rax,0x1570
  6d0a3f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d0a42:	84 c0                	test   al,al
  6d0a44:	74 4a                	je     6d0a90 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6786>
  6d0a46:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0a49:	83 e8 01             	sub    eax,0x1
  6d0a4c:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d0a4f:	83 ea 01             	sub    edx,0x1
  6d0a52:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d0a56:	48 63 ca             	movsxd rcx,edx
  6d0a59:	48 63 f0             	movsxd rsi,eax
  6d0a5c:	48 c1 e6 04          	shl    rsi,0x4
  6d0a60:	48 01 f3             	add    rbx,rsi
  6d0a63:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6d0a67:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6d0a6e:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6d0a71:	83 e9 01             	sub    ecx,0x1
  6d0a74:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d0a78:	48 63 d2             	movsxd rdx,edx
  6d0a7b:	48 98                	cdqe
  6d0a7d:	48 c1 e0 04          	shl    rax,0x4
  6d0a81:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6d0a85:	48 01 d0             	add    rax,rdx
  6d0a88:	48 05 70 15 00 00    	add    rax,0x1570
  6d0a8e:	88 08                	mov    BYTE PTR [rax],cl
  6d0a90:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0a93:	83 e8 01             	sub    eax,0x1
  6d0a96:	85 c0                	test   eax,eax
  6d0a98:	0f 88 88 00 00 00    	js     6d0b26 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x681c>
  6d0a9e:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0aa1:	83 e8 01             	sub    eax,0x1
  6d0aa4:	83 f8 0f             	cmp    eax,0xf
  6d0aa7:	7f 7d                	jg     6d0b26 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x681c>
  6d0aa9:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6d0aad:	78 77                	js     6d0b26 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x681c>
  6d0aaf:	83 7d d8 1f          	cmp    DWORD PTR [rbp-0x28],0x1f
  6d0ab3:	7f 71                	jg     6d0b26 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x681c>
  6d0ab5:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6d0ab8:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0abb:	83 e8 01             	sub    eax,0x1
  6d0abe:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6d0ac2:	48 98                	cdqe
  6d0ac4:	48 63 c9             	movsxd rcx,ecx
  6d0ac7:	48 c1 e1 04          	shl    rcx,0x4
  6d0acb:	48 01 ca             	add    rdx,rcx
  6d0ace:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d0ad2:	48 05 70 15 00 00    	add    rax,0x1570
  6d0ad8:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d0adb:	84 c0                	test   al,al
  6d0add:	74 47                	je     6d0b26 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x681c>
  6d0adf:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0ae2:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d0ae5:	83 ea 01             	sub    edx,0x1
  6d0ae8:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d0aec:	48 63 ca             	movsxd rcx,edx
  6d0aef:	48 63 f0             	movsxd rsi,eax
  6d0af2:	48 c1 e6 04          	shl    rsi,0x4
  6d0af6:	48 01 f3             	add    rbx,rsi
  6d0af9:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6d0afd:	48 81 c1 70 15 00 00 	add    rcx,0x1570
  6d0b04:	0f b6 09             	movzx  ecx,BYTE PTR [rcx]
  6d0b07:	83 e9 01             	sub    ecx,0x1
  6d0b0a:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6d0b0e:	48 63 d2             	movsxd rdx,edx
  6d0b11:	48 98                	cdqe
  6d0b13:	48 c1 e0 04          	shl    rax,0x4
  6d0b17:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6d0b1b:	48 01 d0             	add    rax,rdx
  6d0b1e:	48 05 70 15 00 00    	add    rax,0x1570
  6d0b24:	88 08                	mov    BYTE PTR [rax],cl
  6d0b26:	b8 01 00 00 00       	mov    eax,0x1
  6d0b2b:	e9 25 03 00 00       	jmp    6d0e55 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6b4b>
  6d0b30:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6d0b34:	78 44                	js     6d0b7a <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6870>
  6d0b36:	83 7d dc 0f          	cmp    DWORD PTR [rbp-0x24],0xf
  6d0b3a:	7f 3e                	jg     6d0b7a <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6870>
  6d0b3c:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0b3f:	83 c0 01             	add    eax,0x1
  6d0b42:	85 c0                	test   eax,eax
  6d0b44:	78 34                	js     6d0b7a <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6870>
  6d0b46:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0b49:	83 c0 01             	add    eax,0x1
  6d0b4c:	83 f8 1f             	cmp    eax,0x1f
  6d0b4f:	7f 29                	jg     6d0b7a <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6870>
  6d0b51:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0b54:	8d 48 01             	lea    ecx,[rax+0x1]
  6d0b57:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d0b5a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d0b5e:	48 63 d2             	movsxd rdx,edx
  6d0b61:	48 63 c9             	movsxd rcx,ecx
  6d0b64:	48 c1 e1 04          	shl    rcx,0x4
  6d0b68:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d0b6c:	48 81 c2 dc 05 00 00 	add    rdx,0x5dc
  6d0b73:	c7 04 90 00 00 00 00 	mov    DWORD PTR [rax+rdx*4],0x0
  6d0b7a:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6d0b7e:	78 44                	js     6d0bc4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x68ba>
  6d0b80:	83 7d dc 0f          	cmp    DWORD PTR [rbp-0x24],0xf
  6d0b84:	7f 3e                	jg     6d0bc4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x68ba>
  6d0b86:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0b89:	83 e8 01             	sub    eax,0x1
  6d0b8c:	85 c0                	test   eax,eax
  6d0b8e:	78 34                	js     6d0bc4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x68ba>
  6d0b90:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0b93:	83 e8 01             	sub    eax,0x1
  6d0b96:	83 f8 1f             	cmp    eax,0x1f
  6d0b99:	7f 29                	jg     6d0bc4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x68ba>
  6d0b9b:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0b9e:	8d 48 ff             	lea    ecx,[rax-0x1]
  6d0ba1:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d0ba4:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d0ba8:	48 63 d2             	movsxd rdx,edx
  6d0bab:	48 63 c9             	movsxd rcx,ecx
  6d0bae:	48 c1 e1 04          	shl    rcx,0x4
  6d0bb2:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d0bb6:	48 81 c2 dc 05 00 00 	add    rdx,0x5dc
  6d0bbd:	c7 04 90 00 00 00 00 	mov    DWORD PTR [rax+rdx*4],0x0
  6d0bc4:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6d0bc8:	78 38                	js     6d0c02 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x68f8>
  6d0bca:	83 7d dc 0f          	cmp    DWORD PTR [rbp-0x24],0xf
  6d0bce:	7f 32                	jg     6d0c02 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x68f8>
  6d0bd0:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6d0bd4:	78 2c                	js     6d0c02 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x68f8>
  6d0bd6:	83 7d d8 1f          	cmp    DWORD PTR [rbp-0x28],0x1f
  6d0bda:	7f 26                	jg     6d0c02 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x68f8>
  6d0bdc:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6d0bdf:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d0be2:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d0be6:	48 63 d2             	movsxd rdx,edx
  6d0be9:	48 63 c9             	movsxd rcx,ecx
  6d0bec:	48 c1 e1 04          	shl    rcx,0x4
  6d0bf0:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d0bf4:	48 81 c2 dc 05 00 00 	add    rdx,0x5dc
  6d0bfb:	c7 04 90 00 00 00 00 	mov    DWORD PTR [rax+rdx*4],0x0
  6d0c02:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0c05:	83 c0 01             	add    eax,0x1
  6d0c08:	85 c0                	test   eax,eax
  6d0c0a:	78 4c                	js     6d0c58 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x694e>
  6d0c0c:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0c0f:	83 c0 01             	add    eax,0x1
  6d0c12:	83 f8 0f             	cmp    eax,0xf
  6d0c15:	7f 41                	jg     6d0c58 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x694e>
  6d0c17:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0c1a:	83 c0 01             	add    eax,0x1
  6d0c1d:	85 c0                	test   eax,eax
  6d0c1f:	78 37                	js     6d0c58 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x694e>
  6d0c21:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0c24:	83 c0 01             	add    eax,0x1
  6d0c27:	83 f8 1f             	cmp    eax,0x1f
  6d0c2a:	7f 2c                	jg     6d0c58 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x694e>
  6d0c2c:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0c2f:	8d 48 01             	lea    ecx,[rax+0x1]
  6d0c32:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0c35:	8d 50 01             	lea    edx,[rax+0x1]
  6d0c38:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d0c3c:	48 63 d2             	movsxd rdx,edx
  6d0c3f:	48 63 c9             	movsxd rcx,ecx
  6d0c42:	48 c1 e1 04          	shl    rcx,0x4
  6d0c46:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d0c4a:	48 81 c2 dc 05 00 00 	add    rdx,0x5dc
  6d0c51:	c7 04 90 00 00 00 00 	mov    DWORD PTR [rax+rdx*4],0x0
  6d0c58:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0c5b:	83 c0 01             	add    eax,0x1
  6d0c5e:	85 c0                	test   eax,eax
  6d0c60:	78 4c                	js     6d0cae <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x69a4>
  6d0c62:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0c65:	83 c0 01             	add    eax,0x1
  6d0c68:	83 f8 0f             	cmp    eax,0xf
  6d0c6b:	7f 41                	jg     6d0cae <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x69a4>
  6d0c6d:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0c70:	83 e8 01             	sub    eax,0x1
  6d0c73:	85 c0                	test   eax,eax
  6d0c75:	78 37                	js     6d0cae <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x69a4>
  6d0c77:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0c7a:	83 e8 01             	sub    eax,0x1
  6d0c7d:	83 f8 1f             	cmp    eax,0x1f
  6d0c80:	7f 2c                	jg     6d0cae <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x69a4>
  6d0c82:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0c85:	8d 48 ff             	lea    ecx,[rax-0x1]
  6d0c88:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0c8b:	8d 50 01             	lea    edx,[rax+0x1]
  6d0c8e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d0c92:	48 63 d2             	movsxd rdx,edx
  6d0c95:	48 63 c9             	movsxd rcx,ecx
  6d0c98:	48 c1 e1 04          	shl    rcx,0x4
  6d0c9c:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d0ca0:	48 81 c2 dc 05 00 00 	add    rdx,0x5dc
  6d0ca7:	c7 04 90 00 00 00 00 	mov    DWORD PTR [rax+rdx*4],0x0
  6d0cae:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0cb1:	83 c0 01             	add    eax,0x1
  6d0cb4:	85 c0                	test   eax,eax
  6d0cb6:	78 40                	js     6d0cf8 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x69ee>
  6d0cb8:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0cbb:	83 c0 01             	add    eax,0x1
  6d0cbe:	83 f8 0f             	cmp    eax,0xf
  6d0cc1:	7f 35                	jg     6d0cf8 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x69ee>
  6d0cc3:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6d0cc7:	78 2f                	js     6d0cf8 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x69ee>
  6d0cc9:	83 7d d8 1f          	cmp    DWORD PTR [rbp-0x28],0x1f
  6d0ccd:	7f 29                	jg     6d0cf8 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x69ee>
  6d0ccf:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6d0cd2:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0cd5:	8d 50 01             	lea    edx,[rax+0x1]
  6d0cd8:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d0cdc:	48 63 d2             	movsxd rdx,edx
  6d0cdf:	48 63 c9             	movsxd rcx,ecx
  6d0ce2:	48 c1 e1 04          	shl    rcx,0x4
  6d0ce6:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d0cea:	48 81 c2 dc 05 00 00 	add    rdx,0x5dc
  6d0cf1:	c7 04 90 00 00 00 00 	mov    DWORD PTR [rax+rdx*4],0x0
  6d0cf8:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0cfb:	83 e8 01             	sub    eax,0x1
  6d0cfe:	85 c0                	test   eax,eax
  6d0d00:	78 4c                	js     6d0d4e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6a44>
  6d0d02:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0d05:	83 e8 01             	sub    eax,0x1
  6d0d08:	83 f8 0f             	cmp    eax,0xf
  6d0d0b:	7f 41                	jg     6d0d4e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6a44>
  6d0d0d:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0d10:	83 c0 01             	add    eax,0x1
  6d0d13:	85 c0                	test   eax,eax
  6d0d15:	78 37                	js     6d0d4e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6a44>
  6d0d17:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0d1a:	83 c0 01             	add    eax,0x1
  6d0d1d:	83 f8 1f             	cmp    eax,0x1f
  6d0d20:	7f 2c                	jg     6d0d4e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6a44>
  6d0d22:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0d25:	8d 48 01             	lea    ecx,[rax+0x1]
  6d0d28:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0d2b:	8d 50 ff             	lea    edx,[rax-0x1]
  6d0d2e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d0d32:	48 63 d2             	movsxd rdx,edx
  6d0d35:	48 63 c9             	movsxd rcx,ecx
  6d0d38:	48 c1 e1 04          	shl    rcx,0x4
  6d0d3c:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d0d40:	48 81 c2 dc 05 00 00 	add    rdx,0x5dc
  6d0d47:	c7 04 90 00 00 00 00 	mov    DWORD PTR [rax+rdx*4],0x0
  6d0d4e:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0d51:	83 e8 01             	sub    eax,0x1
  6d0d54:	85 c0                	test   eax,eax
  6d0d56:	78 4c                	js     6d0da4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6a9a>
  6d0d58:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0d5b:	83 e8 01             	sub    eax,0x1
  6d0d5e:	83 f8 0f             	cmp    eax,0xf
  6d0d61:	7f 41                	jg     6d0da4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6a9a>
  6d0d63:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0d66:	83 e8 01             	sub    eax,0x1
  6d0d69:	85 c0                	test   eax,eax
  6d0d6b:	78 37                	js     6d0da4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6a9a>
  6d0d6d:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0d70:	83 e8 01             	sub    eax,0x1
  6d0d73:	83 f8 1f             	cmp    eax,0x1f
  6d0d76:	7f 2c                	jg     6d0da4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6a9a>
  6d0d78:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0d7b:	8d 48 ff             	lea    ecx,[rax-0x1]
  6d0d7e:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0d81:	8d 50 ff             	lea    edx,[rax-0x1]
  6d0d84:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d0d88:	48 63 d2             	movsxd rdx,edx
  6d0d8b:	48 63 c9             	movsxd rcx,ecx
  6d0d8e:	48 c1 e1 04          	shl    rcx,0x4
  6d0d92:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d0d96:	48 81 c2 dc 05 00 00 	add    rdx,0x5dc
  6d0d9d:	c7 04 90 00 00 00 00 	mov    DWORD PTR [rax+rdx*4],0x0
  6d0da4:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0da7:	83 e8 01             	sub    eax,0x1
  6d0daa:	85 c0                	test   eax,eax
  6d0dac:	78 40                	js     6d0dee <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6ae4>
  6d0dae:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0db1:	83 e8 01             	sub    eax,0x1
  6d0db4:	83 f8 0f             	cmp    eax,0xf
  6d0db7:	7f 35                	jg     6d0dee <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6ae4>
  6d0db9:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6d0dbd:	78 2f                	js     6d0dee <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6ae4>
  6d0dbf:	83 7d d8 1f          	cmp    DWORD PTR [rbp-0x28],0x1f
  6d0dc3:	7f 29                	jg     6d0dee <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6ae4>
  6d0dc5:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6d0dc8:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0dcb:	8d 50 ff             	lea    edx,[rax-0x1]
  6d0dce:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d0dd2:	48 63 d2             	movsxd rdx,edx
  6d0dd5:	48 63 c9             	movsxd rcx,ecx
  6d0dd8:	48 c1 e1 04          	shl    rcx,0x4
  6d0ddc:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d0de0:	48 81 c2 dc 05 00 00 	add    rdx,0x5dc
  6d0de7:	c7 04 90 00 00 00 00 	mov    DWORD PTR [rax+rdx*4],0x0
  6d0dee:	b8 01 00 00 00       	mov    eax,0x1
  6d0df3:	eb 60                	jmp    6d0e55 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6b4b>
  6d0df5:	c6 45 f7 00          	mov    BYTE PTR [rbp-0x9],0x0
  6d0df9:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6d0dfe:	74 50                	je     6d0e50 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6b46>
  6d0e00:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0e03:	48 98                	cdqe
  6d0e05:	48 c1 e0 04          	shl    rax,0x4
  6d0e09:	48 89 c2             	mov    rdx,rax
  6d0e0c:	48 03 55 e8          	add    rdx,QWORD PTR [rbp-0x18]
  6d0e10:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d0e13:	48 98                	cdqe
  6d0e15:	0f b6 04 02          	movzx  eax,BYTE PTR [rdx+rax*1]
  6d0e19:	88 45 f7             	mov    BYTE PTR [rbp-0x9],al
  6d0e1c:	80 7d f7 00          	cmp    BYTE PTR [rbp-0x9],0x0
  6d0e20:	75 07                	jne    6d0e29 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6b1f>
  6d0e22:	b8 00 00 00 00       	mov    eax,0x0
  6d0e27:	eb 2c                	jmp    6d0e55 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6b4b>
  6d0e29:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d0e2c:	48 98                	cdqe
  6d0e2e:	48 c1 e0 04          	shl    rax,0x4
  6d0e32:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  6d0e36:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6d0e39:	48 63 ca             	movsxd rcx,edx
  6d0e3c:	0f b6 0c 08          	movzx  ecx,BYTE PTR [rax+rcx*1]
  6d0e40:	83 e9 01             	sub    ecx,0x1
  6d0e43:	48 63 d2             	movsxd rdx,edx
  6d0e46:	88 0c 10             	mov    BYTE PTR [rax+rdx*1],cl
  6d0e49:	b8 01 00 00 00       	mov    eax,0x1
  6d0e4e:	eb 05                	jmp    6d0e55 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6b4b>
  6d0e50:	b8 00 00 00 00       	mov    eax,0x0
  6d0e55:	5b                   	pop    rbx
  6d0e56:	c9                   	leave
  6d0e57:	c3                   	ret
