Static verified ELF disassembly; nearest-symbol annotations removed.

  70f3a4:	55                   	push   rbp
  70f3a5:	48 89 e5             	mov    rbp,rsp
  70f3a8:	53                   	push   rbx
  70f3a9:	48 83 ec 78          	sub    rsp,0x78
  70f3ad:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  70f3b1:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  70f3b4:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  70f3b7:	89 4d bc             	mov    DWORD PTR [rbp-0x44],ecx
  70f3ba:	4c 89 45 b0          	mov    QWORD PTR [rbp-0x50],r8
  70f3be:	44 89 4d ac          	mov    DWORD PTR [rbp-0x54],r9d
  70f3c2:	48 8b 05 ff f0 77 01 	mov    rax,QWORD PTR [rip+0x177f0ff]        # 1e8e4c8
  70f3c9:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  70f3d0:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  70f3d3:	89 d6                	mov    esi,edx
  70f3d5:	48 89 c7             	mov    rdi,rax
  70f3d8:	e8 51 c0 da ff       	call   4bb42e
  70f3dd:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  70f3e1:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  70f3e6:	0f 84 a8 03 00 00    	je     70f794
  70f3ec:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  70f3ef:	89 c6                	mov    esi,eax
  70f3f1:	48 8b 05 28 e5 77 01 	mov    rax,QWORD PTR [rip+0x177e528]        # 1e8d920
  70f3f8:	48 89 c7             	mov    rdi,rax
  70f3fb:	e8 da 72 f0 ff       	call   6166da
  70f400:	83 f8 52             	cmp    eax,0x52
  70f403:	75 1a                	jne    70f41f
  70f405:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  70f409:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70f40c:	66 83 f8 67          	cmp    ax,0x67
  70f410:	75 0d                	jne    70f41f
  70f412:	83 7d bc 04          	cmp    DWORD PTR [rbp-0x44],0x4
  70f416:	7f 07                	jg     70f41f
  70f418:	b8 01 00 00 00       	mov    eax,0x1
  70f41d:	eb 05                	jmp    70f424
  70f41f:	b8 00 00 00 00       	mov    eax,0x0
  70f424:	84 c0                	test   al,al
  70f426:	0f 85 6b 03 00 00    	jne    70f797
  70f42c:	bf e0 00 00 00       	mov    edi,0xe0
  70f431:	e8 ca 5b c4 00       	call   1355000
  70f436:	48 89 c3             	mov    rbx,rax
  70f439:	48 89 d8             	mov    rax,rbx
  70f43c:	48 89 c7             	mov    rdi,rax
  70f43f:	e8 7c 65 02 00       	call   7359c0
  70f444:	48 89 5d d8          	mov    QWORD PTR [rbp-0x28],rbx
  70f448:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  70f44d:	0f 84 45 03 00 00    	je     70f798
  70f453:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  70f456:	83 f8 14             	cmp    eax,0x14
  70f459:	76 07                	jbe    70f462
  70f45b:	c7 45 ac 14 00 00 00 	mov    DWORD PTR [rbp-0x54],0x14
  70f462:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  70f465:	48 98                	cdqe
  70f467:	48 8d 14 c5 00 00 00 	lea    rdx,[rax*8+0x0]
  70f46e:	00 
  70f46f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f473:	48 8d 48 3c          	lea    rcx,[rax+0x3c]
  70f477:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  70f47b:	48 89 c6             	mov    rsi,rax
  70f47e:	48 89 cf             	mov    rdi,rcx
  70f481:	e8 42 cb d3 ff       	call   44bfc8
  70f486:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  70f489:	89 c2                	mov    edx,eax
  70f48b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f48f:	88 50 34             	mov    BYTE PTR [rax+0x34],dl
  70f492:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f496:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  70f499:	89 50 18             	mov    DWORD PTR [rax+0x18],edx
  70f49c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f4a0:	c7 40 28 00 00 00 00 	mov    DWORD PTR [rax+0x28],0x0
  70f4a7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f4ab:	c7 40 24 00 00 00 00 	mov    DWORD PTR [rax+0x24],0x0
  70f4b2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f4b6:	8b 55 40             	mov    edx,DWORD PTR [rbp+0x40]
  70f4b9:	89 50 38             	mov    DWORD PTR [rax+0x38],edx
  70f4bc:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  70f4c3:	00 
  70f4c4:	83 7d 30 00          	cmp    DWORD PTR [rbp+0x30],0x0
  70f4c8:	0f 8e 96 00 00 00    	jle    70f564
  70f4ce:	48 8b 05 f3 ef 77 01 	mov    rax,QWORD PTR [rip+0x177eff3]        # 1e8e4c8
  70f4d5:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  70f4dc:	8b 55 30             	mov    edx,DWORD PTR [rbp+0x30]
  70f4df:	89 d6                	mov    esi,edx
  70f4e1:	48 89 c7             	mov    rdi,rax
  70f4e4:	e8 45 bf da ff       	call   4bb42e
  70f4e9:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  70f4ed:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  70f4f2:	74 70                	je     70f564
  70f4f4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f4f8:	8b 55 30             	mov    edx,DWORD PTR [rbp+0x30]
  70f4fb:	89 50 28             	mov    DWORD PTR [rax+0x28],edx
  70f4fe:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  70f502:	48 89 c7             	mov    rdi,rax
  70f505:	e8 c0 a9 da ff       	call   4b9eca
  70f50a:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  70f50e:	89 42 24             	mov    DWORD PTR [rdx+0x24],eax
  70f511:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  70f515:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  70f51c:	3c 0c                	cmp    al,0xc
  70f51e:	75 30                	jne    70f550
  70f520:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  70f523:	89 c6                	mov    esi,eax
  70f525:	48 8b 05 f4 e3 77 01 	mov    rax,QWORD PTR [rip+0x177e3f4]        # 1e8d920
  70f52c:	48 89 c7             	mov    rdi,rax
  70f52f:	e8 a6 71 f0 ff       	call   6166da
  70f534:	89 c6                	mov    esi,eax
  70f536:	48 8b 05 e3 e3 77 01 	mov    rax,QWORD PTR [rip+0x177e3e3]        # 1e8d920
  70f53d:	48 89 c7             	mov    rdi,rax
  70f540:	e8 83 47 fb ff       	call   6c3cc8
  70f545:	85 c0                	test   eax,eax
  70f547:	74 07                	je     70f550
  70f549:	b8 01 00 00 00       	mov    eax,0x1
  70f54e:	eb 05                	jmp    70f555
  70f550:	b8 00 00 00 00       	mov    eax,0x0
  70f555:	84 c0                	test   al,al
  70f557:	74 0b                	je     70f564
  70f559:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f55d:	c6 80 dc 00 00 00 01 	mov    BYTE PTR [rax+0xdc],0x1
  70f564:	81 7d c0 0f 27 00 00 	cmp    DWORD PTR [rbp-0x40],0x270f
  70f56b:	0f 87 c7 00 00 00    	ja     70f638
  70f571:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  70f574:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  70f57a:	b9 00 00 00 00       	mov    ecx,0x0
  70f57f:	ba 01 00 00 00       	mov    edx,0x1
  70f584:	89 c6                	mov    esi,eax
  70f586:	48 8b 05 93 e3 77 01 	mov    rax,QWORD PTR [rip+0x177e393]        # 1e8d920
  70f58d:	48 89 c7             	mov    rdi,rax
  70f590:	e8 ab 0b fb ff       	call   6c0140
  70f595:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  70f599:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  70f59e:	0f 84 94 00 00 00    	je     70f638
  70f5a4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  70f5a8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f5ab:	48 83 c0 10          	add    rax,0x10
  70f5af:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f5b2:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  70f5b6:	be 18 00 00 00       	mov    esi,0x18
  70f5bb:	48 89 d7             	mov    rdi,rdx
  70f5be:	ff d0                	call   rax
  70f5c0:	89 c2                	mov    edx,eax
  70f5c2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f5c6:	88 50 30             	mov    BYTE PTR [rax+0x30],dl
  70f5c9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  70f5cd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f5d0:	48 83 c0 10          	add    rax,0x10
  70f5d4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f5d7:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  70f5db:	be 19 00 00 00       	mov    esi,0x19
  70f5e0:	48 89 d7             	mov    rdi,rdx
  70f5e3:	ff d0                	call   rax
  70f5e5:	89 c2                	mov    edx,eax
  70f5e7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f5eb:	88 50 31             	mov    BYTE PTR [rax+0x31],dl
  70f5ee:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  70f5f2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f5f5:	48 83 c0 10          	add    rax,0x10
  70f5f9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f5fc:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  70f600:	be 06 00 00 00       	mov    esi,0x6
  70f605:	48 89 d7             	mov    rdi,rdx
  70f608:	ff d0                	call   rax
  70f60a:	89 c2                	mov    edx,eax
  70f60c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f610:	88 50 32             	mov    BYTE PTR [rax+0x32],dl
  70f613:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  70f617:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f61a:	48 83 c0 10          	add    rax,0x10
  70f61e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f621:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  70f625:	be 07 00 00 00       	mov    esi,0x7
  70f62a:	48 89 d7             	mov    rdi,rdx
  70f62d:	ff d0                	call   rax
  70f62f:	89 c2                	mov    edx,eax
  70f631:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f635:	88 50 33             	mov    BYTE PTR [rax+0x33],dl
  70f638:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  70f63b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f63f:	89 50 2c             	mov    DWORD PTR [rax+0x2c],edx
  70f642:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f646:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  70f649:	89 50 1c             	mov    DWORD PTR [rax+0x1c],edx
  70f64c:	8b 45 38             	mov    eax,DWORD PTR [rbp+0x38]
  70f64f:	89 c2                	mov    edx,eax
  70f651:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f655:	88 50 35             	mov    BYTE PTR [rax+0x35],dl
  70f658:	8b 55 28             	mov    edx,DWORD PTR [rbp+0x28]
  70f65b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f65f:	89 50 20             	mov    DWORD PTR [rax+0x20],edx
  70f662:	83 7d 28 00          	cmp    DWORD PTR [rbp+0x28],0x0
  70f666:	74 4b                	je     70f6b3
  70f668:	83 7d 10 00          	cmp    DWORD PTR [rbp+0x10],0x0
  70f66c:	7e 20                	jle    70f68e
  70f66e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f672:	8b 58 2c             	mov    ebx,DWORD PTR [rax+0x2c]
  70f675:	48 8b 05 ec e8 77 01 	mov    rax,QWORD PTR [rip+0x177e8ec]        # 1e8df68
  70f67c:	48 89 c7             	mov    rdi,rax
  70f67f:	e8 06 54 dc ff       	call   4d4a8a
  70f684:	8d 14 03             	lea    edx,[rbx+rax*1]
  70f687:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f68b:	89 50 2c             	mov    DWORD PTR [rax+0x2c],edx
  70f68e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  70f692:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  70f699:	8b 4d 20             	mov    ecx,DWORD PTR [rbp+0x20]
  70f69c:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  70f69f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f6a3:	48 89 c6             	mov    rsi,rax
  70f6a6:	48 89 df             	mov    rdi,rbx
  70f6a9:	e8 3a c0 ef ff       	call   60b6e8
  70f6ae:	e9 e5 00 00 00       	jmp    70f798
  70f6b3:	83 7d 10 ff          	cmp    DWORD PTR [rbp+0x10],0xffffffff
  70f6b7:	75 25                	jne    70f6de
  70f6b9:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  70f6bd:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  70f6c4:	8b 4d 20             	mov    ecx,DWORD PTR [rbp+0x20]
  70f6c7:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  70f6ca:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f6ce:	48 89 c6             	mov    rsi,rax
  70f6d1:	48 89 df             	mov    rdi,rbx
  70f6d4:	e8 83 c0 ef ff       	call   60b75c
  70f6d9:	e9 ba 00 00 00       	jmp    70f798
  70f6de:	83 7d 10 00          	cmp    DWORD PTR [rbp+0x10],0x0
  70f6e2:	7e 42                	jle    70f726
  70f6e4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f6e8:	8b 58 2c             	mov    ebx,DWORD PTR [rax+0x2c]
  70f6eb:	48 8b 05 76 e8 77 01 	mov    rax,QWORD PTR [rip+0x177e876]        # 1e8df68
  70f6f2:	48 89 c7             	mov    rdi,rax
  70f6f5:	e8 90 53 dc ff       	call   4d4a8a
  70f6fa:	8d 14 03             	lea    edx,[rbx+rax*1]
  70f6fd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f701:	89 50 2c             	mov    DWORD PTR [rax+0x2c],edx
  70f704:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  70f708:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  70f70f:	8b 4d 20             	mov    ecx,DWORD PTR [rbp+0x20]
  70f712:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  70f715:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f719:	48 89 c6             	mov    rsi,rax
  70f71c:	48 89 df             	mov    rdi,rbx
  70f71f:	e8 8a bd ef ff       	call   60b4ae
  70f724:	eb 72                	jmp    70f798
  70f726:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f72a:	8b 70 1c             	mov    esi,DWORD PTR [rax+0x1c]
  70f72d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f731:	44 8b 48 2c          	mov    r9d,DWORD PTR [rax+0x2c]
  70f735:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f739:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  70f73c:	41 89 c0             	mov    r8d,eax
  70f73f:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  70f743:	8b 4d ac             	mov    ecx,DWORD PTR [rbp-0x54]
  70f746:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  70f74a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  70f74e:	c7 44 24 18 01 00 00 	mov    DWORD PTR [rsp+0x18],0x1
  70f755:	00 
  70f756:	8b 7d 40             	mov    edi,DWORD PTR [rbp+0x40]
  70f759:	89 7c 24 10          	mov    DWORD PTR [rsp+0x10],edi
  70f75d:	48 8b 7d e0          	mov    rdi,QWORD PTR [rbp-0x20]
  70f761:	48 89 7c 24 08       	mov    QWORD PTR [rsp+0x8],rdi
  70f766:	89 34 24             	mov    DWORD PTR [rsp],esi
  70f769:	48 89 de             	mov    rsi,rbx
  70f76c:	48 89 c7             	mov    rdi,rax
  70f76f:	e8 3a 01 00 00       	call   70f8ae
  70f774:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  70f779:	74 1d                	je     70f798
  70f77b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f77f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f782:	48 83 c0 08          	add    rax,0x8
  70f786:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f789:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  70f78d:	48 89 d7             	mov    rdi,rdx
  70f790:	ff d0                	call   rax
  70f792:	eb 04                	jmp    70f798
  70f794:	90                   	nop
  70f795:	eb 01                	jmp    70f798
  70f797:	90                   	nop
  70f798:	48 83 c4 78          	add    rsp,0x78
  70f79c:	5b                   	pop    rbx
  70f79d:	c9                   	leave
  70f79e:	c3                   	ret
